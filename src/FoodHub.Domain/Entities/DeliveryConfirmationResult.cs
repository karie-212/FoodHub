namespace FoodHub.Domain.Entities;

public record DeliveryConfirmationResult(bool Success, OrderStatus Status, int RemainingAttempts);
