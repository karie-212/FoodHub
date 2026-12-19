using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record LogoutCommand(string RefreshToken);

/// <summary>
/// Thu hồi refresh token khi đăng xuất; không báo lỗi nếu token không tồn tại để tránh rò rỉ thông tin.
/// </summary>
public class LogoutCommandHandler(IRefreshTokenRepository refreshTokens, TimeProvider clock)
{
    public async Task HandleAsync(LogoutCommand cmd, CancellationToken ct = default)
    {
        var raw = cmd.RefreshToken?.Trim();
        if (string.IsNullOrWhiteSpace(raw))
            return;

        var stored = await refreshTokens.FindByHashAsync(RefreshTokens.Hash(raw), ct);
        if (stored is null || stored.IsRevoked)
            return;

        stored.Revoke(clock.GetUtcNow().UtcDateTime);
        await refreshTokens.SaveChangesAsync(ct);
    }
}
