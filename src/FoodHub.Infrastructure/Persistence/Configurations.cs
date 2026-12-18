using FoodHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodHub.Infrastructure.Persistence;

// Khoá Guid do Domain tự sinh -> ValueGeneratedNever() để EF coi entity mới là INSERT
internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("Users");
        b.HasKey(u => u.Id);
        b.Property(u => u.Id).ValueGeneratedNever();
        b.Property(u => u.FullName).HasMaxLength(100).IsRequired();
        b.Property(u => u.Phone).HasMaxLength(20).IsRequired();
        b.HasIndex(u => u.Phone).IsUnique();
        b.Property(u => u.PasswordHash).IsRequired();
        b.Ignore(u => u.Role);
        b.Property<Guid>(FoodHubDbContext.VersionProperty).IsConcurrencyToken();

        b.HasDiscriminator<string>("UserType")
            .HasValue<Customer>("Customer")
            .HasValue<RestaurantOwner>("RestaurantOwner")
            .HasValue<Shipper>("Shipper");
    }
}

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> b)
    {
        b.Property(c => c.DefaultAddress).HasMaxLength(250);
    }
}

internal class ShipperConfiguration : IEntityTypeConfiguration<Shipper>
{
    public void Configure(EntityTypeBuilder<Shipper> b)
    {
        b.Ignore(s => s.ActiveOrderCount);
        b.HasMany(s => s.Orders)
            .WithOne(o => o.Shipper)
            .HasForeignKey(o => o.ShipperId)
            .OnDelete(DeleteBehavior.Restrict);
        b.Navigation(s => s.Orders).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> b)
    {
        b.ToTable("Restaurants");
        b.HasKey(r => r.Id);
        b.Property(r => r.Id).ValueGeneratedNever();
        b.Property(r => r.Name).HasMaxLength(150).IsRequired();
        b.Property(r => r.Slug).HasMaxLength(Restaurant.MaxSlugLength).IsRequired();
        b.HasIndex(r => r.Slug).IsUnique();
        b.Property(r => r.Address).HasMaxLength(250).IsRequired();

        b.HasOne(r => r.Owner)
            .WithOne(o => o.Restaurant)
            .HasForeignKey<Restaurant>(r => r.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        b.HasMany(r => r.MenuItems)
            .WithOne(m => m.Restaurant)
            .HasForeignKey(m => m.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(r => r.MenuItems).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> b)
    {
        b.ToTable("MenuItems");
        b.HasKey(m => m.Id);
        b.Property(m => m.Id).ValueGeneratedNever();
        b.Property(m => m.Name).HasMaxLength(150).IsRequired();
        b.Property(m => m.Price).HasPrecision(18, 2);
    }
}

internal class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> b)
    {
        b.ToTable("Carts");
        b.HasKey(c => c.Id);
        b.Property(c => c.Id).ValueGeneratedNever();
        b.HasIndex(c => c.CustomerId).IsUnique();
        b.HasOne<Customer>().WithOne().HasForeignKey<Cart>(c => c.CustomerId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<Restaurant>().WithMany().HasForeignKey(c => c.RestaurantId).OnDelete(DeleteBehavior.SetNull);
        b.Ignore(c => c.Total);
        b.Ignore(c => c.IsEmpty);

        b.HasMany(c => c.Items)
            .WithOne()
            .HasForeignKey(i => i.CartId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(c => c.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> b)
    {
        b.ToTable("CartItems");
        b.HasKey(i => i.Id);
        b.Property(i => i.Id).ValueGeneratedNever();
        b.HasOne(i => i.MenuItem).WithMany().HasForeignKey(i => i.MenuItemId).OnDelete(DeleteBehavior.Cascade);
        b.Ignore(i => i.Subtotal);
    }
}

internal class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders");
        b.HasKey(o => o.Id);
        b.Property(o => o.Id).ValueGeneratedNever();
        b.Property(o => o.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(o => o.DeliveryAddress).HasMaxLength(250).IsRequired();
        b.Property(o => o.Phone).HasMaxLength(20).IsRequired();
        b.Property(o => o.ShippingFee).HasPrecision(18, 2);
        b.Property(o => o.CancelReason).HasMaxLength(250);
        b.Property(o => o.FailureReason).HasMaxLength(250);

        b.Property<string>("_deliveryCode").HasColumnName("DeliveryCode").HasMaxLength(6).IsRequired();
        b.Property<Guid>(FoodHubDbContext.VersionProperty).IsConcurrencyToken();

        b.Ignore(o => o.ItemsTotal);
        b.Ignore(o => o.Total);
        b.Ignore(o => o.IsActive);

        b.HasOne(o => o.Customer).WithMany().HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(o => o.Restaurant).WithMany().HasForeignKey(o => o.RestaurantId).OnDelete(DeleteBehavior.Restrict);

        b.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

        b.HasIndex(o => new { o.ShipperId, o.Status });
        b.HasIndex(o => new { o.RestaurantId, o.Status });
    }
}

internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.ToTable("OrderItems");
        b.HasKey(i => i.Id);
        b.Property(i => i.Id).ValueGeneratedNever();
        b.Property(i => i.ItemName).HasMaxLength(150).IsRequired();
        b.Property(i => i.UnitPrice).HasPrecision(18, 2);
        b.Ignore(i => i.Subtotal);
    }
}

internal class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.ToTable("RefreshTokens");
        b.HasKey(t => t.Id);
        b.Property(t => t.Id).ValueGeneratedNever();
        b.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();
        b.HasIndex(t => t.TokenHash).IsUnique();
        b.HasIndex(t => t.UserId);
        b.Ignore(t => t.IsRevoked);

        b.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
