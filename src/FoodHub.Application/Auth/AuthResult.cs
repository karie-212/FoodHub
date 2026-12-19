using System.Security.Cryptography;
using System.Text;
using FoodHub.Application.Abstractions;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public static class RefreshTokens
{
    public static readonly TimeSpan DefaultLifetime = TimeSpan.FromDays(7);

    public static string GenerateRaw()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }

    public static string Hash(string rawToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexStringLower(hash);
    }
}

public record AuthResult(
    Guid UserId,
    string FullName,
    UserRole Role,
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt)
{
    public static async Task<AuthResult> IssueAsync(
        User user,
        IJwtTokenGenerator tokens,
        IRefreshTokenRepository refreshTokens,
        TimeProvider clock,
        CancellationToken ct = default)
    {
        var generated = tokens.Generate(user);
        var rawRefresh = RefreshTokens.GenerateRaw();
        var entity = Domain.Entities.RefreshToken.Create(
            user.Id,
            RefreshTokens.Hash(rawRefresh),
            clock.GetUtcNow().UtcDateTime,
            RefreshTokens.DefaultLifetime);

        await refreshTokens.AddAsync(entity, ct);
        await refreshTokens.SaveChangesAsync(ct);

        return new(user.Id, user.FullName, user.Role, generated.AccessToken, rawRefresh, generated.ExpiresAt);
    }
}
