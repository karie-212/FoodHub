using FoodHub.Domain.Common;
                                                                                                             
namespace FoodHub.Domain.Entities;                                                                           

public class MenuItem
{
    public const decimal MaxPrice = 100_000_000m;

    private MenuItem() { }

    internal MenuItem(Restaurant restaurant, string name, decimal price)
    {
        Restaurant = restaurant;
        RestaurantId = restaurant.Id;
        Name = Guard.NotBlank(name, "Tên món", 150);
        Price = Guard.Positive(price, "Giá món", MaxPrice);
        IsAvailable = true;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid RestaurantId { get; private set; }
    public Restaurant Restaurant { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public bool IsAvailable { get; private set; }
}