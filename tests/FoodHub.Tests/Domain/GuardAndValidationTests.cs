using FluentAssertions;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Exceptions;

namespace FoodHub.Tests.Domain;

public class GuardAndValidationTests
{
    [Fact]
    public void User_FullNameExceeds100Chars_ThrowsValidationError()
    {
        var longName = new string('A', 101);

        var act = () => new Customer(longName, "0910000001", "hash", null);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public void Customer_DefaultAddressExceeds250Chars_ThrowsValidationError()
    {
        var longAddress = new string('A', 251);

        var act = () => new Customer("Khách", "0910000001", "hash", longAddress);

        act.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public void Restaurant_NameExceeds150OrAddressExceeds250_ThrowsValidationError()
    {
        var owner = new RestaurantOwner("Chủ quán", "0900000001", "hash");

        var badName = () => new Restaurant(owner, new string('Q', 151), "12 Nguyễn Trãi");
        var badAddr = () => new Restaurant(owner, "Quán A", new string('D', 251));

        badName.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
        badAddr.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public void MenuItem_NameTooLongOrPriceExceeds100Million_ThrowsValidationError()
    {
        var rest = TestData.Restaurant();

        var badName = () => rest.AddMenuItem(new string('M', 151), 30_000);
        var badPrice = () => rest.AddMenuItem("Cơm", 100_000_001m);

        badName.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
        badPrice.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public void Order_ActiveStatuses_IsReadOnlyAndCannotBeMutated()
    {
        Order.ActiveStatuses.Should().BeAssignableTo<IReadOnlyList<OrderStatus>>();
        var asList = (IList<OrderStatus>)Order.ActiveStatuses;

        var act = () => asList[0] = OrderStatus.Cancelled;

        act.Should().Throw<NotSupportedException>();
    }

    [Theory]
    [InlineData("0321234567")]
    [InlineData("0561234567")]
    [InlineData("0791234567")]
    [InlineData("0861234567")]
    [InlineData("0901000001")]
    [InlineData("0911000001")]
    [InlineData("0921000001")]
    [InlineData("0909000001")]
    public void User_ValidVietnamMobilePhone_Succeeds(string validPhone)
    {
        var user = new Customer("Nguyễn Minh An", validPhone, "hash", "Q.1");

        user.Phone.Should().Be(validPhone);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0123456789")]
    [InlineData("0281234567")]
    [InlineData("0951234567")]
    [InlineData("091100001")]
    [InlineData("09110000011")]
    [InlineData("0911000abc")]
    public void User_InvalidVietnamMobilePhone_ThrowsValidationError(string invalidPhone)
    {
        var act = () => new Customer("Nguyễn Minh An", invalidPhone, "hash", "Q.1");

        act.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }
}
