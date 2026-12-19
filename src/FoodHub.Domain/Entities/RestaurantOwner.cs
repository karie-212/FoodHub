namespace FoodHub.Domain.Entities; 

public class RestaurantOwner : User
{
    private RestaurantOwner() { }

    public RestaurantOwner(string fullName, string phone, string passwordHash) 
        : base(fullName, phone, passwordHash) { }

    public Restaurant? Restaurant { get; private set; }

    public override UserRole Role => UserRole.RestaurantOwner;                                                                
}