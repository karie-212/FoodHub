using FluentAssertions;
using FoodHub.Application.Abstractions;
using FoodHub.Application.Auth;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Interfaces;
using Moq;

namespace FoodHub.Tests.Application;

public class RefreshTokenHandlersTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IJwtTokenGenerator> _tokens = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokens = new();
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Refresh_ValidToken_RotatesAndRevokesOldToken()
    {
        var user = new Customer("Khách An", "0910000001", "hashed", "Q.1");
        var rawOld = "old-raw-refresh-token";
        var oldEntity = RefreshToken.Create(user.Id, RefreshTokens.Hash(rawOld), _clock.GetUtcNow().UtcDateTime, TimeSpan.FromDays(7));
        var expiresAt = _clock.GetUtcNow().UtcDateTime.AddMinutes(15);

        _refreshTokens.Setup(r => r.FindByHashAsync(RefreshTokens.Hash(rawOld), default)).ReturnsAsync(oldEntity);
        _users.Setup(u => u.GetByIdAsync(user.Id, default)).ReturnsAsync(user);
        _tokens.Setup(t => t.Generate(user)).Returns(new GeneratedToken("new-jwt", expiresAt));

        var handler = new RefreshCommandHandler(_users.Object, _tokens.Object, _refreshTokens.Object, _clock);
        var res = await handler.HandleAsync(new RefreshCommand(rawOld));

        res.AccessToken.Should().Be("new-jwt");
        res.RefreshToken.Should().NotBeNullOrWhiteSpace().And.NotBe(rawOld);
        oldEntity.IsRevoked.Should().BeTrue();
        _refreshTokens.Verify(r => r.AddAsync(It.Is<RefreshToken>(t => t.UserId == user.Id), default), Times.Once);
        _refreshTokens.Verify(r => r.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Refresh_ReusedRevokedToken_RevokesAllUserSessionsAndThrowsUnauthorized()
    {
        var userId = Guid.NewGuid();
        var raw = "stolen-reused-token";
        var revoked = RefreshToken.Create(userId, RefreshTokens.Hash(raw), _clock.GetUtcNow().UtcDateTime.AddHours(-2), TimeSpan.FromDays(7));
        revoked.Revoke(_clock.GetUtcNow().UtcDateTime.AddHours(-1));

        _refreshTokens.Setup(r => r.FindByHashAsync(RefreshTokens.Hash(raw), default)).ReturnsAsync(revoked);

        var handler = new RefreshCommandHandler(_users.Object, _tokens.Object, _refreshTokens.Object, _clock);
        var act = () => handler.HandleAsync(new RefreshCommand(raw));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        _refreshTokens.Verify(r => r.RevokeAllForUserAsync(userId, _clock.GetUtcNow().UtcDateTime, default), Times.Once);
        _refreshTokens.Verify(r => r.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Refresh_ExpiredToken_ThrowsUnauthorizedWithoutIssuingNewToken()
    {
        var raw = "expired-token";
        var expired = RefreshToken.Create(Guid.NewGuid(), RefreshTokens.Hash(raw), _clock.GetUtcNow().UtcDateTime.AddDays(-8), TimeSpan.FromDays(7));
        _refreshTokens.Setup(r => r.FindByHashAsync(RefreshTokens.Hash(raw), default)).ReturnsAsync(expired);

        var handler = new RefreshCommandHandler(_users.Object, _tokens.Object, _refreshTokens.Object, _clock);
        var act = () => handler.HandleAsync(new RefreshCommand(raw));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
        _refreshTokens.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), default), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("unknown-token")]
    public async Task Refresh_MissingOrUnknownToken_ThrowsUnauthorized(string raw)
    {
        var handler = new RefreshCommandHandler(_users.Object, _tokens.Object, _refreshTokens.Object, _clock);
        var act = () => handler.HandleAsync(new RefreshCommand(raw));

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Logout_ActiveToken_RevokesAndSaves()
    {
        var raw = "active-logout-token";
        var active = RefreshToken.Create(Guid.NewGuid(), RefreshTokens.Hash(raw), _clock.GetUtcNow().UtcDateTime, TimeSpan.FromDays(7));
        _refreshTokens.Setup(r => r.FindByHashAsync(RefreshTokens.Hash(raw), default)).ReturnsAsync(active);

        var handler = new LogoutCommandHandler(_refreshTokens.Object, _clock);
        await handler.HandleAsync(new LogoutCommand(raw));

        active.IsRevoked.Should().BeTrue();
        _refreshTokens.Verify(r => r.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task Logout_UnknownToken_SucceedsSilentlyWithoutSaving()
    {
        var handler = new LogoutCommandHandler(_refreshTokens.Object, _clock);
        await handler.HandleAsync(new LogoutCommand("non-existent"));

        _refreshTokens.Verify(r => r.SaveChangesAsync(default), Times.Never);
    }

    private sealed class FakeTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}
