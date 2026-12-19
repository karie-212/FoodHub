namespace FoodHub.Domain.Entities;

public class Shipper : User
{
    public const int MaxActiveOrders = 2;

    private readonly List<Order> _orders = [];

    private Shipper() { }

    public Shipper(string fullName, string phone, string passwordHash)
        : base(fullName, phone, passwordHash) { }

    public override UserRole Role => UserRole.Shipper;

    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    public int ActiveOrderCount => _orders.Count(o => o.IsActive);
}
