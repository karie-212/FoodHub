using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using FoodHub.API.Common;
using FoodHub.Application.Abstractions;
using FoodHub.Application.Auth;
using FoodHub.Domain.Interfaces;
using FoodHub.Infrastructure.Persistence;
using FoodHub.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<BearerAuthTransformer>());

var conn = builder.Configuration.GetConnectionString("FoodHub")
    ?? throw new InvalidOperationException("Thiếu ConnectionStrings:FoodHub.");
builder.Services.AddDbContext<FoodHubDbContext>(o => o.UseNpgsql(conn));

var jwtSection = builder.Configuration.GetSection(JwtSettings.SectionName);
var jwtSettings = jwtSection.Get<JwtSettings>() ?? new JwtSettings();
var jwtKeyBytes = jwtSettings.ValidateAndGetKeyBytes();

builder.Services.Configure<JwtSettings>(jwtSection);
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtRegisteredClaimNames.Name,
            RoleClaimType = JwtTokenGenerator.RoleClaimType
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var sub = context.Principal?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                    ?? context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!Guid.TryParse(sub, out var userId))
                {
                    context.Fail("Token thiếu định danh người dùng hợp lệ.");
                    return;
                }

                var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                var user = await users.GetByIdAsync(userId, context.HttpContext.RequestAborted);
                if (user is null)
                    context.Fail("Phiên đăng nhập không còn hợp lệ.");
            },
            OnChallenge = async context =>
            {
                context.HandleResponse();
                if (context.Response.HasStarted) return;

                context.Response.Headers.WWWAuthenticate = "Bearer";
                var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await ProblemResponse.WriteAsync(
                    context.HttpContext, problemDetails,
                    StatusCodes.Status401Unauthorized, "UNAUTHORIZED", "Chưa đăng nhập",
                    "Chưa đăng nhập hoặc token không hợp lệ.");
            },
            OnForbidden = async context =>
            {
                if (context.Response.HasStarted) return;

                var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await ProblemResponse.WriteAsync(
                    context.HttpContext, problemDetails,
                    StatusCodes.Status403Forbidden, "FORBIDDEN", "Không có quyền",
                    "Bạn không có quyền thực hiện chức năng này.");
            }
        };
    });
builder.Services.AddAuthorization();

var authPermitLimit = builder.Configuration.GetValue("RateLimiting:AuthPermitLimit", 20);
var confirmPermitLimit = builder.Configuration.GetValue("RateLimiting:ConfirmDeliveryPermitLimit", 20);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, _) =>
    {
        if (context.HttpContext.Response.HasStarted) return;
        var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        await ProblemResponse.WriteAsync(
            context.HttpContext, problemDetails,
            StatusCodes.Status429TooManyRequests, "TOO_MANY_REQUESTS", "Quá nhiều yêu cầu",
            "Bạn đã gửi quá nhiều yêu cầu trong thời gian ngắn, vui lòng thử lại sau.");
    };
    options.AddPolicy("auth", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = authPermitLimit,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
    options.AddPolicy("delivery-confirm", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = confirmPermitLimit,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
});

var corsSection = builder.Configuration.GetSection("Cors:AllowedOrigins");
var configuredOrigins = corsSection.Get<string[]>();
if (configuredOrigins is null && !string.IsNullOrWhiteSpace(corsSection.Value))
    configuredOrigins = corsSection.Value.Split(',', StringSplitOptions.RemoveEmptyEntries);

var allowedOrigins = (configuredOrigins ?? [])
    .Select(o => o.Trim())
    .Where(o => !string.IsNullOrWhiteSpace(o))
    .Distinct(StringComparer.OrdinalIgnoreCase)
    .ToArray();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedOrigins.Contains("*"))
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("X-Total-Count");
        else if (allowedOrigins.Length > 0)
            policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("X-Total-Count");
    });
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();

// Tự động đăng ký toàn bộ Command/Query Handler (*Handler) trong FoodHub.Application
// Giúp 3 thành viên (A, B, C) thêm Handler ở nhánh riêng mà không cần sửa Program.cs (0% Git conflict)
var applicationAssembly = typeof(LoginCommandHandler).Assembly;
foreach (var handlerType in applicationAssembly.GetTypes()
    .Where(t => t is { IsClass: true, IsAbstract: false } && t.Name.EndsWith("Handler", StringComparison.Ordinal)))
{
    builder.Services.AddScoped(handlerType);
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await DbSeeder.InitializeAsync(
        scope.ServiceProvider.GetRequiredService<FoodHubDbContext>(),
        scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
        reset: app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Database:ResetOnStartup"));
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(o =>
    {
        o.WithTitle("FoodHub OOSD API");
        o.WithTheme(ScalarTheme.Purple);
        o.AddPreferredSecuritySchemes("Bearer");
        o.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
    app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();
}
else
{
    app.UseHsts();
    app.MapGet("/", () => Results.Ok(new { status = "Running" })).ExcludeFromDescription();
}

app.UseCors();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapGet("/healthz", () => Results.Ok(new { status = "Healthy" })).ExcludeFromDescription();
app.MapControllers();

app.Run();

// Cho WebApplicationFactory<Program> trong integration test
public partial class Program;
