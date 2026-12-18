using FoodHub.Application.Abstractions;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record RegisterRestaurantOwnerCommand(
    string FullName, string Phone, string Password, string RestaurantName, string RestaurantAddress);

public class RegisterRestaurantOwnerCommandHandler(
    IUserRepository users,
    IRestaurantRepository restaurants,
    IPasswordHasher hasher,
    IJwtTokenGenerator tokens,
    IRefreshTokenRepository refreshTokens,
    TimeProvider clock)
{
    public async Task<AuthResult> HandleAsync(RegisterRestaurantOwnerCommand cmd, CancellationToken ct = default)
    {
        await RegistrationRules.EnsureValidAsync(users, cmd.Phone, cmd.Password, ct);

        var owner = new RestaurantOwner(cmd.FullName, cmd.Phone.Trim(), hasher.Hash(cmd.Password));
        var restaurant = new Restaurant(owner, cmd.RestaurantName, cmd.RestaurantAddress);

        // Nếu trùng tên quán với quán khác đã tồn tại, gắn hậu tố 6 ký tự GUID để giữ slug duy nhất
        while (await restaurants.SlugExistsAsync(restaurant.Slug, ct))
            restaurant.AppendShortGuidSuffix();

        await restaurants.AddAsync(restaurant, ct);
        return await AuthResult.IssueAsync(owner, tokens, refreshTokens, clock, ct);
    }
}
