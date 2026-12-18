namespace FoodHub.Domain.Entities;

public class Cart
{
    public const int MaxQuantityPerItem = 99;

    private readonly List<CartItem> _items = [];

    private Cart() { }

    public Cart(Guid customerId)
    {
        CustomerId = customerId;
    }

    public Guid Id { get; private set; } = Guid.NewGuid(); 
    public Guid CustomerId { get; private set; } 
    public Guid? RestaurantId { get; private set; }

    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();
    public bool IsEmpty => _items.Count == 0;
    public decimal Total => _items.Sum(i => i.Subtotal);
}