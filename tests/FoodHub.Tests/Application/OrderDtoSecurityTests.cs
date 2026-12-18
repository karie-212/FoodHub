using FluentAssertions;
using FoodHub.Application.Orders;

namespace FoodHub.Tests.Application;

public class OrderDtoSecurityTests
{
    [Fact]
    public void OrderDto_DoesNotDeclareDeliveryCodeProperty()
    {
        var propertyNames = typeof(OrderDto).GetProperties().Select(p => p.Name);

        propertyNames.Should().NotContain(name =>
            name.Contains("DeliveryCode", StringComparison.OrdinalIgnoreCase));
    }
}
