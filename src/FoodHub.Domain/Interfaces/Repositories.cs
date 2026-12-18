using FoodHub.Domain.Entities;

namespace FoodHub.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default);
    Task<bool> PhoneExistsAsync(string phone, CancellationToken ct = default);
    Task<bool> IsCustomerAsync(Guid userId, CancellationToken ct = default);
    Task<bool> IsRestaurantOwnerAsync(Guid userId, CancellationToken ct = default);
    Task<Shipper?> GetShipperWithActiveOrdersAsync(Guid shipperId, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
}

public interface IRestaurantRepository
{
    Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken ct = default);
    Task<Restaurant?> GetByIdAsync(Guid restaurantId, CancellationToken ct = default);
    Task<Restaurant?> GetByIdWithMenuAsync(Guid restaurantId, CancellationToken ct = default);
    Task<Restaurant?> GetBySlugWithMenuAsync(string slug, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default);
    Task<Restaurant?> GetByOwnerIdAsync(Guid ownerId, CancellationToken ct = default);
    Task<MenuItem?> GetMenuItemAsync(Guid menuItemId, CancellationToken ct = default);
    Task AddAsync(Restaurant restaurant, CancellationToken ct = default);
    Task UpdateAsync(Restaurant restaurant, CancellationToken ct = default);
}

public interface ICartRepository
{
    Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default);
    Task AddAsync(Cart cart, CancellationToken ct = default);
    Task UpdateAsync(Cart cart, CancellationToken ct = default);
}

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetByRestaurantAsync(Guid restaurantId, OrderStatus? status, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetAvailableForShipperAsync(CancellationToken ct = default);
    Task<IEnumerable<Order>> GetByShipperAsync(Guid shipperId, bool activeOnly, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    Task UpdateAsync(Order order, CancellationToken ct = default);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(RefreshToken token, CancellationToken ct = default);
    Task RevokeAllForUserAsync(Guid userId, DateTime utcNow, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
