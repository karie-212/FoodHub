namespace FoodHub.Domain.Entities;

public class CartItem
{
    private CartItem() { }

    internal CartItem(MenuItem menuItem, int quantity)
    {
        MenuItem = menuItem;
        MenuItemId = menuItem.Id;
        Quantity = quantity;     
    }
     
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid CartId { get; private set; }
    public Guid MenuItemId { get; private set; }
    public MenuItem MenuItem { get; private set; } = null!;
    public int Quantity { get; internal set; }             

    public decimal Subtotal => MenuItem.Price * Quantity;
}