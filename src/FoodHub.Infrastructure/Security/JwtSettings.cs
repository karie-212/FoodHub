using System.Text;

namespace FoodHub.Infrastructure.Security;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    public const int MinSecretKeyBytes = 32;

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SecretKey { get; init; } = string.Empty;
    public int ExpirationMinutes { get; init; } = 15;

    public byte[] ValidateAndGetKeyBytes()
    {
        if (string.IsNullOrWhiteSpace(SecretKey))
            throw new InvalidOperationException("Thiếu cấu hình Jwt:SecretKey.");

        var keyBytes = Encoding.UTF8.GetBytes(SecretKey);
        if (keyBytes.Length < MinSecretKeyBytes)
            throw new InvalidOperationException($"Jwt:SecretKey phải có ít nhất {MinSecretKeyBytes} byte.");

        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience))
            throw new InvalidOperationException("Thiếu cấu hình Jwt:Issuer hoặc Jwt:Audience.");

        if (ExpirationMinutes <= 0)
            throw new InvalidOperationException("Jwt:ExpirationMinutes phải lớn hơn 0.");

        return keyBytes;
    }
}
