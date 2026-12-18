using System.Text.RegularExpressions;
using FoodHub.Domain.Exceptions;

namespace FoodHub.Domain.Common;

public static partial class Guard
{
    // Chuẩn 10 chữ số di động các nhà mạng VN (Viettel, VinaPhone, MobiFone, Vietnamobile, Gmobile, Wintel/ITelecom).
    public const string VietnamPhoneRegexPattern = @"^0(3[2-9]|5[25689]|7[06-9]|8[1-9]|9[0-46-9])\d{7}$";

    [GeneratedRegex(VietnamPhoneRegexPattern)]
    private static partial Regex VietnamPhoneRegex();

    public static string NotBlank(string? value, string fieldName, int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("VALIDATION_ERROR", $"{fieldName} không được để trống.");

        var trimmed = value.Trim();
        if (maxLength is int max && trimmed.Length > max)
            throw new DomainException("VALIDATION_ERROR", $"{fieldName} không được vượt quá {max} ký tự.");
        return trimmed;
    }

    public static string Phone(string? value, string fieldName = "Số điện thoại")
    {
        var trimmed = NotBlank(value, fieldName, 20);
        if (!VietnamPhoneRegex().IsMatch(trimmed))
            throw new DomainException("VALIDATION_ERROR",
                $"{fieldName} phải là số di động Việt Nam hợp lệ gồm 10 chữ số (đầu số 03, 05, 07, 08, 09).");
        return trimmed;
    }

    public static string? OptionalMaxLength(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new DomainException("VALIDATION_ERROR", $"{fieldName} không được vượt quá {maxLength} ký tự.");
        return trimmed;
    }

    public static decimal Positive(decimal value, string fieldName, decimal? maxValue = null)
    {
        if (value <= 0)
            throw new DomainException("VALIDATION_ERROR", $"{fieldName} phải lớn hơn 0.");
        if (maxValue is decimal max && value > max)
            throw new DomainException("VALIDATION_ERROR", $"{fieldName} không được vượt quá {max:N0}.");
        return value;
    }
}
