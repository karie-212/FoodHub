namespace FoodHub.Domain.Entities;

// Snapshot tên và giá món tại thời điểm đặt đơn 
public class OrderItem 
{
    private OrderItem() { }

    internal OrderItem(Guid menuItemId, string itemName, decimal unitPrice, int quantity)
    {
        MenuItemId = menuItemId;
        ItemName = itemName; 
        UnitPrice = unitPrice;
        Quantity = quantity; 
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OrderId { get; private set; }
    public Guid MenuItemId { get; private set; }
    public string ItemName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; } 
    public int Quantity { get; private set; }

    public decimal Subtotal => UnitPrice * Quantity;
}