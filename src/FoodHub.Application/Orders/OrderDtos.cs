using FoodHub.Domain.Entities;

namespace FoodHub.Application.Orders;

public record OrderItemDto(Guid MenuItemId, string ItemName, decimal UnitPrice, int Quantity, decimal Subtotal);

// Cố ý không trả DeliveryCode trong DTO chung; khách xem qua endpoint riêng
public record OrderDto(
    Guid Id,
    OrderStatus Status,
    Guid RestaurantId,
    string RestaurantName,
    string RestaurantAddress,
    Guid CustomerId,
    string CustomerName,
    Guid? ShipperId,
    string? ShipperName,
    string DeliveryAddress,
    string Phone,
    IReadOnlyList<OrderItemDto> Items,
    decimal ItemsTotal,
    decimal ShippingFee,
    decimal Total,
    int FailedCodeAttempts,
    string? CancelReason,
    string? FailureReason,
    DateTime CreatedAt);

public record DeliveryCodeDto(Guid OrderId, string DeliveryCode);

public record ConfirmDeliveryResultDto(bool Success, OrderStatus Status, int RemainingAttempts, string Message);

public static class OrderMapping
{
    public static OrderDto ToDto(this Order o) => new(
        o.Id,
        o.Status,
        o.RestaurantId,
        o.Restaurant?.Name ?? string.Empty,
        o.Restaurant?.Address ?? string.Empty,
        o.CustomerId,
        o.Customer?.FullName ?? string.Empty,
        o.ShipperId,
        o.Shipper?.FullName,
        o.DeliveryAddress,
        o.Phone,
        o.Items.Select(i => new OrderItemDto(i.MenuItemId, i.ItemName, i.UnitPrice, i.Quantity, i.Subtotal)).ToList(),
        o.ItemsTotal,
        o.ShippingFee,
        o.Total,
        o.FailedCodeAttempts,
        o.CancelReason,
        o.FailureReason,
        o.CreatedAt);

    public static List<OrderDto> ToDtos(this IEnumerable<Order> orders) =>
        orders.OrderByDescending(o => o.CreatedAt).Select(o => o.ToDto()).ToList();

    public static List<OrderDto> ToDtosOldestFirst(this IEnumerable<Order> orders) =>
        orders.OrderBy(o => o.CreatedAt).Select(o => o.ToDto()).ToList();
}
