using FoodHub.Domain.Common;
using FoodHub.Domain.Exceptions;
using FoodHub.Domain.Interfaces;

namespace FoodHub.Application.Auth;

internal static class RegistrationRules
{
    public const int MinPasswordLength = 6;

    public static async Task EnsureValidAsync(IUserRepository users, string? phone, string? password, CancellationToken ct)
    {
        var normalized = Guard.Phone(phone);

        if (string.IsNullOrWhiteSpace(password) || password.Length < MinPasswordLength)
            throw new DomainException("VALIDATION_ERROR", $"Mật khẩu phải có ít nhất {MinPasswordLength} ký tự.");

        if (await users.PhoneExistsAsync(normalized, ct))
            throw new DomainException("PHONE_ALREADY_REGISTERED", "Số điện thoại đã được đăng ký.");
    }
}
