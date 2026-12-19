using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Infrastructure.Persistence;

public class UserRepository(FoodHubDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

    public Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Phone == phone, ct);

    public Task<bool> PhoneExistsAsync(string phone, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Phone == phone, ct);

    public Task<bool> IsCustomerAsync(Guid userId, CancellationToken ct = default) =>
        db.Customers.AnyAsync(c => c.Id == userId, ct);

    public Task<bool> IsRestaurantOwnerAsync(Guid userId, CancellationToken ct = default) =>
        db.RestaurantOwners.AnyAsync(o => o.Id == userId, ct);

    // Chỉ nạp các đơn active để kiểm tra giới hạn đơn của shipper
    public Task<Shipper?> GetShipperWithActiveOrdersAsync(Guid shipperId, CancellationToken ct = default) =>
        db.Shippers
            .Include(s => s.Orders.Where(o => Order.ActiveStatuses.Contains(o.Status)))
            .FirstOrDefaultAsync(s => s.Id == shipperId, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }
}

public class RestaurantRepository(FoodHubDbContext db) : IRestaurantRepository
{
    public async Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken ct = default) =>
        await db.Restaurants.AsNoTracking().ToListAsync(ct);

    public Task<Restaurant?> GetByIdAsync(Guid restaurantId, CancellationToken ct = default) =>
        db.Restaurants.Include(r => r.Owner).FirstOrDefaultAsync(r => r.Id == restaurantId, ct);

    public Task<Restaurant?> GetByIdWithMenuAsync(Guid restaurantId, CancellationToken ct = default) =>
        db.Restaurants.AsNoTracking().Include(r => r.MenuItems).FirstOrDefaultAsync(r => r.Id == restaurantId, ct);

    public Task<Restaurant?> GetBySlugWithMenuAsync(string slug, CancellationToken ct = default) =>
        db.Restaurants.AsNoTracking().Include(r => r.MenuItems).FirstOrDefaultAsync(r => r.Slug == slug, ct);

    public Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default) =>
        db.Restaurants.AnyAsync(r => r.Slug == slug, ct);

    public Task<Restaurant?> GetByOwnerIdAsync(Guid ownerId, CancellationToken ct = default) =>
        db.Restaurants.Include(r => r.MenuItems).FirstOrDefaultAsync(r => r.OwnerId == ownerId, ct);

    public Task<MenuItem?> GetMenuItemAsync(Guid menuItemId, CancellationToken ct = default) =>
        db.MenuItems.Include(m => m.Restaurant).FirstOrDefaultAsync(m => m.Id == menuItemId, ct);

    public async Task AddAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Restaurant restaurant, CancellationToken ct = default) => db.SaveEntityAsync(restaurant, ct);
}

public class CartRepository(FoodHubDbContext db) : ICartRepository
{
    public Task<Cart?> GetByCustomerIdAsync(Guid customerId, CancellationToken ct = default) =>
        db.Carts
            .Include(c => c.Items).ThenInclude(i => i.MenuItem).ThenInclude(m => m.Restaurant)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId, ct);

    public async Task AddAsync(Cart cart, CancellationToken ct = default)
    {
        db.Carts.Add(cart);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Cart cart, CancellationToken ct = default) => db.SaveEntityAsync(cart, ct);
}

public class OrderRepository(FoodHubDbContext db) : IOrderRepository
{
    private IQueryable<Order> WithDetails() =>
        db.Orders
            .Include(o => o.Items)
            .Include(o => o.Restaurant)
            .Include(o => o.Customer)
            .Include(o => o.Shipper);

    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken ct = default) =>
        WithDetails().FirstOrDefaultAsync(o => o.Id == orderId, ct);

    public async Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId, CancellationToken ct = default) =>
        await WithDetails().AsNoTracking().Where(o => o.CustomerId == customerId).ToListAsync(ct);

    public async Task<IEnumerable<Order>> GetByRestaurantAsync(Guid restaurantId, OrderStatus? status, CancellationToken ct = default)
    {
        var query = WithDetails().AsNoTracking().Where(o => o.RestaurantId == restaurantId);
        if (status is not null)
            query = query.Where(o => o.Status == status);
        return await query.ToListAsync(ct);
    }

    public async Task<IEnumerable<Order>> GetAvailableForShipperAsync(CancellationToken ct = default) =>
        await WithDetails().AsNoTracking()
            .Where(o => o.ShipperId == null &&
                        (o.Status == OrderStatus.Preparing || o.Status == OrderStatus.ReadyForPickup))
            .OrderBy(o => o.CreatedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<Order>> GetByShipperAsync(Guid shipperId, bool activeOnly, CancellationToken ct = default)
    {
        var query = WithDetails().AsNoTracking().Where(o => o.ShipperId == shipperId);
        if (activeOnly)
            query = query.Where(o => Order.ActiveStatuses.Contains(o.Status));
        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Order order, CancellationToken ct = default) => db.SaveEntityAsync(order, ct);
}

public class RefreshTokenRepository(FoodHubDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken ct = default) =>
        db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public Task AddAsync(RefreshToken token, CancellationToken ct = default)
    {
        db.RefreshTokens.Add(token);
        return Task.CompletedTask;
    }

    public async Task RevokeAllForUserAsync(Guid userId, DateTime utcNow, CancellationToken ct = default)
    {
        var active = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(ct);
        foreach (var token in active)
            token.Revoke(utcNow);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}

internal static class DbContextExtensions
{
    public static async Task SaveEntityAsync<T>(this FoodHubDbContext db, T entity, CancellationToken ct) where T : class
    {
        if (db.Entry(entity).State == EntityState.Detached)
            db.Update(entity);
        await db.SaveChangesAsync(ct);
    }
}
