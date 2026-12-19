using FoodHub.Domain.Exceptions;

namespace FoodHub.Domain.Entities;

public partial class Order
{
    public const int MaxCodeAttempts = 5;

    public static readonly IReadOnlyList<OrderStatus> ActiveStatuses =
        Array.AsReadOnly([OrderStatus.Preparing, OrderStatus.ReadyForPickup, OrderStatus.Delivering]);

    private readonly List<OrderItem> _items = [];

    // Giữ private để mã xác nhận chỉ trả cho đúng khách của đơn (R3)
    private string _deliveryCode = string.Empty;

    private Order() { }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public OrderStatus Status { get; private set; }

    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;

    public Guid RestaurantId { get; private set; }
    public Restaurant Restaurant { get; private set; } = null!;

    public Guid? ShipperId { get; private set; }
    public Shipper? Shipper { get; private set; }

    public string DeliveryAddress { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public decimal ShippingFee { get; private set; }
    public int FailedCodeAttempts { get; private set; }
    public string? CancelReason { get; private set; }
    public string? FailureReason { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal ItemsTotal => _items.Sum(i => i.Subtotal);
    public decimal Total => ItemsTotal + ShippingFee;
    public bool IsActive => ShipperId is not null && ActiveStatuses.Contains(Status);

    private void EnsureStatus(OrderStatus expected, string message)
    {
        if (Status != expected)
            throw new DomainException("INVALID_ORDER_STATUS", $"{message} (Trạng thái hiện tại: {Status})");
    }

    private void EnsureCustomer(Guid customerId)
    {
        if (CustomerId != customerId)
            throw new DomainException("NOT_YOUR_ORDER", "Đơn hàng không thuộc về bạn.");
    }

    private void EnsureShipper(Guid shipperId)
    {
        if (ShipperId != shipperId)
            throw new DomainException("NOT_YOUR_ORDER", "Đơn hàng không được giao cho bạn.");
    }
}
