using FluentAssertions;
using FoodHub.Domain.Entities;
using FoodHub.Domain.Exceptions;

namespace FoodHub.Tests.Domain;

public class RefreshTokenTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc);
    private const string SampleHash = "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3";

    [Fact]
    public void Create_ValidInput_IsActiveUntilExpiry()
    {
        var userId = Guid.NewGuid();
        var token = RefreshToken.Create(userId, SampleHash, Now, TimeSpan.FromDays(7));

        token.UserId.Should().Be(userId);
        token.TokenHash.Should().Be(SampleHash);
        token.IsRevoked.Should().BeFalse();
        token.IsActive(Now.AddDays(6)).Should().BeTrue();
        token.IsExpired(Now.AddDays(7)).Should().BeTrue();
        token.IsActive(Now.AddDays(7)).Should().BeFalse();
    }

    [Fact]
    public void Revoke_SetsRevokedAtOnceAndMarksInactive()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), SampleHash, Now, TimeSpan.FromDays(7));
        var firstRevoke = Now.AddHours(1);

        token.Revoke(firstRevoke);
        token.Revoke(Now.AddHours(2));

        token.IsRevoked.Should().BeTrue();
        token.RevokedAt.Should().Be(firstRevoke);
        token.IsActive(Now.AddMinutes(30)).Should().BeFalse();
    }

    [Fact]
    public void Create_EmptyUserId_ThrowsValidationError()
    {
        var act = () => RefreshToken.Create(Guid.Empty, SampleHash, Now, TimeSpan.FromDays(7));

        act.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveLifetime_ThrowsValidationError(int minutes)
    {
        var act = () => RefreshToken.Create(Guid.NewGuid(), SampleHash, Now, TimeSpan.FromMinutes(minutes));

        act.Should().Throw<DomainException>().Which.Code.Should().Be("VALIDATION_ERROR");
    }
}
