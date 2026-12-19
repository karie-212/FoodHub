using FluentAssertions;
using FoodHub.Domain.Entities;

namespace FoodHub.Tests.Domain;

public class FoundationTests
{
    [Fact]
    public void ActiveStatuses_ContainsExactThreeActiveStatesAndIsReadOnly()
    {
        Order.ActiveStatuses.Should().BeEquivalentTo(
            [OrderStatus.Preparing, OrderStatus.ReadyForPickup, OrderStatus.Delivering]);

        var act = () => ((IList<OrderStatus>)Order.ActiveStatuses).Add(OrderStatus.Pending);
        act.Should().Throw<NotSupportedException>();
    }

    [Fact]
    public void DomainConstants_MatchCoreBusinessInvariants()
    {
        Cart.MaxQuantityPerItem.Should().Be(99);
        Shipper.MaxActiveOrders.Should().Be(2);
        Order.MaxCodeAttempts.Should().Be(5);
    }

    [Fact]
    public void Order_IsPartialClassWithEncapsulatedDeliveryCode()
    {
        var deliveryCodeProp = typeof(Order).GetProperty("DeliveryCode");
        deliveryCodeProp.Should().BeNull("Mã 6 số phải được đóng gói private (R3), không mở public property");
    }
}
