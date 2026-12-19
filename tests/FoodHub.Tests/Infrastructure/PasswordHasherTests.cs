using System.Security.Cryptography;
using FluentAssertions;
using FoodHub.Infrastructure.Security;

namespace FoodHub.Tests.Infrastructure;

public class PasswordHasherTests
{
    private readonly PasswordHasher _sut = new();

    [Fact]
    public void Hash_ProducesArgon2idPhcFormatWithUniqueSalt()
    {
        var hash1 = _sut.Hash("123456");
        var hash2 = _sut.Hash("123456");

        hash1.Should().StartWith("$argon2id$v=19$m=19456,t=2,p=1$");
        hash2.Should().StartWith("$argon2id$v=19$m=19456,t=2,p=1$");
        hash1.Should().NotBe(hash2);
        hash1.Split('$').Should().HaveCount(6);
    }

    [Fact]
    public void Verify_MatchingPassword_ReturnsTrue()
    {
        var hash = _sut.Hash("FoodHub@2026!");

        _sut.Verify("FoodHub@2026!", hash).Should().BeTrue();
        _sut.Verify("WrongPass", hash).Should().BeFalse();
    }

    [Theory]
    [InlineData("", "$argon2id$v=19$m=19456,t=2,p=1$AAAA$BBBB")]
    [InlineData("123456", "")]
    [InlineData("123456", "invalid-format")]
    [InlineData("123456", "$argon2id$v=18$m=19456,t=2,p=1$AAAA$BBBB")]
    [InlineData("123456", "$argon2id$v=19$m=99999999,t=2,p=1$AAAA$BBBB")]
    [InlineData("123456", "$argon2id$v=19$m=19456,t=2,p=1$not!base64$BBBB")]
    public void Verify_MalformedOrUnsupportedHash_ReturnsFalse(string password, string storedHash)
    {
        _sut.Verify(password, storedHash).Should().BeFalse();
    }

    [Fact]
    public void Verify_LegacyPbkdf2Format_RemainsCompatible()
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var derived = Rfc2898DeriveBytes.Pbkdf2("123456", salt, 100_000, HashAlgorithmName.SHA256, 32);
        var legacyHash = $"100000.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(derived)}";

        _sut.Verify("123456", legacyHash).Should().BeTrue();
        _sut.Verify("wrong", legacyHash).Should().BeFalse();
    }
}
