using FoodHub.Application.Abstractions;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record RegisterShipperCommand(string FullName, string Phone, string Password);

public class RegisterShipperCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtTokenGenerator tokens,
    IRefreshTokenRepository refreshTokens,
    TimeProvider clock)
{
    public async Task<AuthResult> HandleAsync(RegisterShipperCommand cmd, CancellationToken ct = default)
    {
        await RegistrationRules.EnsureValidAsync(users, cmd.Phone, cmd.Password, ct);

        var shipper = new Shipper(cmd.FullName, cmd.Phone.Trim(), hasher.Hash(cmd.Password));
        await users.AddAsync(shipper, ct);
        return await AuthResult.IssueAsync(shipper, tokens, refreshTokens, clock, ct);
    }
}
