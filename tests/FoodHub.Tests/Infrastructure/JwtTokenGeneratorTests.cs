using System.IdentityModel.Tokens.Jwt;
using System.Text;
using FluentAssertions;
using FoodHub.Domain.Entities;
using FoodHub.Infrastructure.Security;
using FoodHub.Tests.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FoodHub.Tests.Infrastructure;

public class JwtTokenGeneratorTests
{
    private static readonly JwtSettings ValidSettings = new()
    {
        Issuer = "FoodHub.API",
        Audience = "FoodHub.Client",
        SecretKey = "FoodHub-Test-Secret-Key-At-Least-32-Bytes-Long!",
        ExpirationMinutes = 120
    };

    [Fact]
    public void Generate_ValidUser_ProducesVerifiableTokenWithExpectedClaims()
    {
        var generator = new JwtTokenGenerator(Options.Create(ValidSettings));
        var shipper = TestData.Shipper();

        var before = DateTime.UtcNow;
        var generated = generator.Generate(shipper);
        var after = DateTime.UtcNow;

        generated.AccessToken.Should().NotBeNullOrWhiteSpace();
        generated.ExpiresAt.Should().BeAfter(before.AddMinutes(119)).And.BeBefore(after.AddMinutes(121));

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(generated.AccessToken, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = ValidSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = ValidSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ValidSettings.SecretKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = JwtRegisteredClaimNames.Name,
            RoleClaimType = JwtTokenGenerator.RoleClaimType
        }, out _);

        principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value.Should().Be(shipper.Id.ToString());
        principal.FindFirst(JwtTokenGenerator.RoleClaimType)?.Value.Should().Be(nameof(UserRole.Shipper));
        principal.FindFirst(JwtRegisteredClaimNames.Name)?.Value.Should().Be(shipper.FullName);
        principal.IsInRole(nameof(UserRole.Shipper)).Should().BeTrue();
    }

    [Theory]
    [InlineData("too-short")]
    [InlineData("                                ")]
    public void ValidateAndGetKeyBytes_InvalidSecretKey_Throws(string secretKey)
    {
        var settings = new JwtSettings
        {
            Issuer = "FoodHub.API",
            Audience = "FoodHub.Client",
            SecretKey = secretKey,
            ExpirationMinutes = 120
        };

        var act = () => settings.ValidateAndGetKeyBytes();

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void ValidateAndGetKeyBytes_NonPositiveExpiration_Throws(int expirationMinutes)
    {
        var settings = new JwtSettings
        {
            Issuer = "FoodHub.API",
            Audience = "FoodHub.Client",
            SecretKey = ValidSettings.SecretKey,
            ExpirationMinutes = expirationMinutes
        };

        var act = () => settings.ValidateAndGetKeyBytes();

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData("", "FoodHub.Client")]
    [InlineData("FoodHub.API", "   ")]
    public void ValidateAndGetKeyBytes_MissingIssuerOrAudience_Throws(string issuer, string audience)
    {
        var settings = new JwtSettings
        {
            Issuer = issuer,
            Audience = audience,
            SecretKey = ValidSettings.SecretKey,
            ExpirationMinutes = 120
        };

        var act = () => settings.ValidateAndGetKeyBytes();

        act.Should().Throw<InvalidOperationException>();
    }
}
