using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

public record GetCurrentUserQuery(Guid UserId);

public record CurrentUserDto(
    Guid UserId,
    string FullName,
    string Phone,
    UserRole Role,
    string? DefaultAddress,
    Guid? RestaurantId,
    string? RestaurantName,
    string? RestaurantSlug);

public class GetCurrentUserQueryHandler(IUserRepository users, IRestaurantRepository restaurants)
{
    public async Task<CurrentUserDto> HandleAsync(GetCurrentUserQuery query, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(query.UserId, ct)
            ?? throw new UnauthorizedAccessException("Phiên đăng nhập không còn hợp lệ.");

        var defaultAddress = (user as Customer)?.DefaultAddress;
        Guid? restaurantId = null;
        string? restaurantName = null;
        string? restaurantSlug = null;

        if (user is RestaurantOwner)
        {
            var restaurant = await restaurants.GetByOwnerIdAsync(user.Id, ct);
            restaurantId = restaurant?.Id;
            restaurantName = restaurant?.Name;
            restaurantSlug = restaurant?.Slug;
        }

        return new CurrentUserDto(
            user.Id,
            user.FullName,
            user.Phone,
            user.Role,
            defaultAddress,
            restaurantId,
            restaurantName,
            restaurantSlug);
    }
}
