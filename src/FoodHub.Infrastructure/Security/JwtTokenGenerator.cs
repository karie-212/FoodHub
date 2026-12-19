using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FoodHub.Application.Abstractions;
using FoodHub.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FoodHub.Infrastructure.Security;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    public const string RoleClaimType = "role";

    private readonly JwtSettings _settings;
    private readonly SigningCredentials _signingCredentials;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();

    public JwtTokenGenerator(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
        var keyBytes = _settings.ValidateAndGetKeyBytes();
        _signingCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);
    }

    public GeneratedToken Generate(User user)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(_settings.ExpirationMinutes);

        var claims = new Claim[]
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(RoleClaimType, user.Role.ToString()),
            new(JwtRegisteredClaimNames.Name, user.FullName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: _signingCredentials);

        return new GeneratedToken(_tokenHandler.WriteToken(token), expiresAt);
    }
}
