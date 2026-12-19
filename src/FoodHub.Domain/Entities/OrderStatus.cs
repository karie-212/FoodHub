namespace FoodHub.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Preparing,
    ReadyForPickup,
    Delivering,
    Delivered,
    Cancelled,
    DeliveryFailed
}