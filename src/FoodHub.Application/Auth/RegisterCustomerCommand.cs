using FoodHub.Application.Abstractions;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record RegisterCustomerCommand(string FullName, string Phone, string Password, string? DefaultAddress);

public class RegisterCustomerCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtTokenGenerator tokens,
    IRefreshTokenRepository refreshTokens,
    TimeProvider clock)
{
    public async Task<AuthResult> HandleAsync(RegisterCustomerCommand cmd, CancellationToken ct = default)
    {
        await RegistrationRules.EnsureValidAsync(users, cmd.Phone, cmd.Password, ct);

        var customer = new Customer(cmd.FullName, cmd.Phone.Trim(), hasher.Hash(cmd.Password), cmd.DefaultAddress);
        await users.AddAsync(customer, ct);
        return await AuthResult.IssueAsync(customer, tokens, refreshTokens, clock, ct);
    }
}
