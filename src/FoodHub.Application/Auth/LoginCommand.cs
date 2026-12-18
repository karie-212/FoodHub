using FoodHub.Application.Abstractions;
using FoodHub.Domain.Exceptions;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record LoginCommand(string Phone, string Password);

public class LoginCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtTokenGenerator tokens,
    IRefreshTokenRepository refreshTokens,
    TimeProvider clock)
{
    public async Task<AuthResult> HandleAsync(LoginCommand cmd, CancellationToken ct = default)
    {
        var user = await users.GetByPhoneAsync(cmd.Phone?.Trim() ?? string.Empty, ct);
        if (user is null || !hasher.Verify(cmd.Password ?? string.Empty, user.PasswordHash))
            throw new DomainException("INVALID_CREDENTIALS", "Số điện thoại hoặc mật khẩu không đúng.");

        return await AuthResult.IssueAsync(user, tokens, refreshTokens, clock, ct);
    }
}
