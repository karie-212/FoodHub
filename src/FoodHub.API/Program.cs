using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(o =>
    {
        o.WithTitle("FoodHub OOSD API");
        o.WithTheme(ScalarTheme.Purple);
    });
    app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();
}
else
{
    app.MapGet("/", () => Results.Ok(new { status = "Running" })).ExcludeFromDescription();
}

app.MapGet("/healthz", () => Results.Ok(new { status = "Healthy" })).ExcludeFromDescription();
app.MapControllers();

app.Run();

public partial class Program;
