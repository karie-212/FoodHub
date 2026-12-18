using FluentAssertions;
using FoodHub.Application.Abstractions;
using FoodHub.Application.Auth;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;
using Moq;

namespace FoodHub.Tests.Application;

public class AuthHandlersTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IRestaurantRepository> _restaurants = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenGenerator> _tokens = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();

    [Fact]
    public async Task Login_ValidCredentials_ReturnsAccessTokenAndExpiry()
    {
        var customer = new Customer("Khách An", "0910000001", "hashed", "100 ĐBP");
        var expiresAt = DateTime.UtcNow.AddHours(2);
        _users.Setup(u => u.GetByPhoneAsync("0910000001", default)).ReturnsAsync(customer);
        _hasher.Setup(h => h.Verify("123456", "hashed")).Returns(true);
        _tokens.Setup(t => t.Generate(customer)).Returns(new GeneratedToken("jwt-token", expiresAt));

        var handler = new LoginCommandHandler(_users.Object, _hasher.Object, _tokens.Object, _refreshTokens.Object, TimeProvider.System);
        var result = await handler.HandleAsync(new LoginCommand("0910000001", "123456"));

        result.UserId.Should().Be(customer.Id);
        result.Role.Should().Be(UserRole.Customer);
        result.AccessToken.Should().Be("jwt-token");
        result.RefreshToken.Should().NotBeNullOrWhiteSpace();
        result.ExpiresAt.Should().Be(expiresAt);
        _refreshTokens.Verify(r => r.AddAsync(It.Is<RefreshToken>(t => t.UserId == customer.Id), default), Times.Once);
        _refreshTokens.Verify(r => r.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task RegisterCustomer_ValidInput_ReturnsAccessToken()
    {
        var expiresAt = DateTime.UtcNow.AddHours(2);
        _users.Setup(u => u.PhoneExistsAsync("0910000099", default)).ReturnsAsync(false);
        _hasher.Setup(h => h.Hash("123456")).Returns("hashed");
        _tokens.Setup(t => t.Generate(It.IsAny<Customer>())).Returns(new GeneratedToken("reg-token", expiresAt));

        var handler = new RegisterCustomerCommandHandler(_users.Object, _hasher.Object, _tokens.Object, _refreshTokens.Object, TimeProvider.System);
        var result = await handler.HandleAsync(new RegisterCustomerCommand("Khách Mới", "0910000099", "123456", "Q.1"));

        result.AccessToken.Should().Be("reg-token");
        result.RefreshToken.Should().NotBeNullOrWhiteSpace();
        result.Role.Should().Be(UserRole.Customer);
        _users.Verify(u => u.AddAsync(It.IsAny<Customer>(), default), Times.Once);
        _refreshTokens.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), default), Times.Once);
    }

    [Fact]
    public async Task GetCurrentUser_Customer_ReturnsDefaultAddressAndPhone()
    {
        var customer = new Customer("Khách An", "0910000001", "hashed", "100 Điện Biên Phủ");
        _users.Setup(u => u.GetByIdAsync(customer.Id, default)).ReturnsAsync(customer);

        var handler = new GetCurrentUserQueryHandler(_users.Object, _restaurants.Object);
        var me = await handler.HandleAsync(new GetCurrentUserQuery(customer.Id));

        me.UserId.Should().Be(customer.Id);
        me.Phone.Should().Be("0910000001");
        me.Role.Should().Be(UserRole.Customer);
        me.DefaultAddress.Should().Be("100 Điện Biên Phủ");
        me.RestaurantId.Should().BeNull();
    }

    [Fact]
    public async Task GetCurrentUser_Owner_ReturnsOwnedRestaurant()
    {
        var owner = new RestaurantOwner("Chủ Quán", "0900000001", "hashed");
        var restaurant = new Restaurant(owner, "Cơm Tấm Ba Tâm", "53 Phạm Hữu Lầu");
        _users.Setup(u => u.GetByIdAsync(owner.Id, default)).ReturnsAsync(owner);
        _restaurants.Setup(r => r.GetByOwnerIdAsync(owner.Id, default)).ReturnsAsync(restaurant);

        var handler = new GetCurrentUserQueryHandler(_users.Object, _restaurants.Object);
        var me = await handler.HandleAsync(new GetCurrentUserQuery(owner.Id));

        me.Role.Should().Be(UserRole.RestaurantOwner);
        me.RestaurantId.Should().Be(restaurant.Id);
        me.RestaurantName.Should().Be("Cơm Tấm Ba Tâm");
        me.RestaurantSlug.Should().Be("com-tam-ba-tam");
    }

    [Fact]
    public async Task RegisterRestaurantOwner_DuplicateSlug_AppendsSixCharGuidSuffix()
    {
        var expiresAt = DateTime.UtcNow.AddHours(2);
        Restaurant? captured = null;
        _users.Setup(u => u.PhoneExistsAsync("0381234567", default)).ReturnsAsync(false);
        _hasher.Setup(h => h.Hash("123456")).Returns("hashed");
        _tokens.Setup(t => t.Generate(It.IsAny<RestaurantOwner>())).Returns(new GeneratedToken("owner-token", expiresAt));
        _restaurants.Setup(r => r.SlugExistsAsync("com-tam-ba-tam", default)).ReturnsAsync(true);
        _restaurants.Setup(r => r.SlugExistsAsync(It.Is<string>(s => s != "com-tam-ba-tam"), default)).ReturnsAsync(false);
        _restaurants.Setup(r => r.AddAsync(It.IsAny<Restaurant>(), default))
            .Callback<Restaurant, CancellationToken>((r, _) => captured = r)
            .Returns(Task.CompletedTask);

        var handler = new RegisterRestaurantOwnerCommandHandler(
            _users.Object, _restaurants.Object, _hasher.Object, _tokens.Object, _refreshTokens.Object, TimeProvider.System);

        var result = await handler.HandleAsync(new RegisterRestaurantOwnerCommand(
            "Chủ Quán Mới", "0381234567", "123456", "Cơm Tấm Ba Tâm", "123 Lê Lợi, Cao Lãnh"));

        result.AccessToken.Should().Be("owner-token");
        captured.Should().NotBeNull();
        captured!.Slug.Should().MatchRegex("^com-tam-ba-tam-[0-9a-f]{6}$");
        captured.IsOpen.Should().BeTrue();
    }

    [Fact]
    public async Task GetCurrentUser_NotFound_ThrowsUnauthorizedAccessException()
    {
        var handler = new GetCurrentUserQueryHandler(_users.Object, _restaurants.Object);

        var act = () => handler.HandleAsync(new GetCurrentUserQuery(Guid.NewGuid()));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
