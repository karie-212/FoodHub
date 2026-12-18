using FoodHub.Domain.Common;

namespace FoodHub.Domain.Entities;

public class Customer : User 
{
    private Customer() { }

    public Customer(string fullName, string phone, string passwordHash, string? defaultAddress)
        : base(fullName, phone, passwordHash)
    {
        DefaultAddress = Guard.OptionalMaxLength(defaultAddress, "Địa chỉ mặc định", 250); 
    }

    public string? DefaultAddress { get; private set; }

    public override UserRole Role => UserRole.Customer; 
}