using FoodHub.Application.Abstractions;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record RefreshCommand(string RefreshToken);

/// <summary>
/// Xoay vòng refresh token (dùng một lần). Nếu phát hiện dùng lại token đã thu hồi,
/// toàn bộ phiên đăng nhập của người dùng bị khoá để chống đánh cắp token.
/// </summary>
public class RefreshCommandHandler(
    IUserRepository users,
    IJwtTokenGenerator tokens,
    IRefreshTokenRepository refreshTokens,
    TimeProvider clock)
{
    public async Task<AuthResult> HandleAsync(RefreshCommand cmd, CancellationToken ct = default)
    {
        var raw = cmd.RefreshToken?.Trim();
        if (string.IsNullOrWhiteSpace(raw))
            throw new UnauthorizedAccessException("Refresh token không hợp lệ.");

        var now = clock.GetUtcNow().UtcDateTime;
        var stored = await refreshTokens.FindByHashAsync(RefreshTokens.Hash(raw), ct)
            ?? throw new UnauthorizedAccessException("Refresh token không hợp lệ.");

        if (stored.IsRevoked)
        {
            await refreshTokens.RevokeAllForUserAsync(stored.UserId, now, ct);
            await refreshTokens.SaveChangesAsync(ct);
            throw new UnauthorizedAccessException("Refresh token đã bị thu hồi; toàn bộ phiên đăng nhập đã bị khoá.");
        }

        if (stored.IsExpired(now))
            throw new UnauthorizedAccessException("Refresh token đã hết hạn.");

        var user = await users.GetByIdAsync(stored.UserId, ct)
            ?? throw new UnauthorizedAccessException("Tài khoản không còn tồn tại.");

        stored.Revoke(now);
        return await AuthResult.IssueAsync(user, tokens, refreshTokens, clock, ct);
    }
}
