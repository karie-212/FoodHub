using FoodHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Infrastructure.Persistence;

public class FoodHubDbContext(DbContextOptions<FoodHubDbContext> options) : DbContext(options)
{
    internal const string VersionProperty = "Version";

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RestaurantOwner> RestaurantOwners => Set<RestaurantOwner>();
    public DbSet<Shipper> Shippers => Set<Shipper>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FoodHubDbContext).Assembly);
    }

    // Xoay token Version (optimistic concurrency) cho Order và Shipper khi gán đơn (chống race R2).
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ChangeTracker.DetectChanges();

        foreach (var entry in ChangeTracker.Entries<Order>().ToList())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
                continue;

            entry.Property(VersionProperty).CurrentValue = Guid.NewGuid();

            var shipperAssigned = entry.State == EntityState.Modified && entry.Property(o => o.ShipperId).IsModified;
            if (shipperAssigned && entry.Entity.ShipperId is Guid shipperId)
            {
                var shipperEntry = ChangeTracker.Entries<Shipper>().FirstOrDefault(s => s.Entity.Id == shipperId);
                if (shipperEntry is not null)
                    shipperEntry.Property(VersionProperty).CurrentValue = Guid.NewGuid();
            }
        }

        foreach (var entry in ChangeTracker.Entries<Shipper>().ToList())
        {
            if (entry.State == EntityState.Added)
                entry.Property(VersionProperty).CurrentValue = Guid.NewGuid();
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
