using System.Security.Cryptography;
using System.Text;
using FoodHub.Application.Abstractions;
using Konscious.Security.Cryptography;

namespace FoodHub.Infrastructure.Security;

// Định dạng hash Argon2id theo chuẩn PHC: $argon2id$v=19$m=19456,t=2,p=1${salt}${hash}
public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int MemorySizeKb = 19_456; // 19 MiB (chuẩn khuyến nghị OWASP)
    private const int Iterations = 2;
    private const int Parallelism = 1;
    private const int Argon2Version = 19;

    public string Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = ComputeArgon2Id(password, salt, MemorySizeKb, Iterations, Parallelism, HashSize);
        return $"$argon2id$v={Argon2Version}$m={MemorySizeKb},t={Iterations},p={Parallelism}${EncodeBase64NoPadding(salt)}${EncodeBase64NoPadding(hash)}";
    }

    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(passwordHash))
            return false;

        if (passwordHash.StartsWith("$argon2id$", StringComparison.Ordinal))
            return VerifyArgon2Id(password, passwordHash);

        return VerifyLegacyPbkdf2(password, passwordHash);
    }

    private static bool VerifyArgon2Id(string password, string passwordHash)
    {
        // Format: ["", "argon2id", "v=19", "m=...,t=...,p=...", "<salt>", "<hash>"]
        var parts = passwordHash.Split('$');
        if (parts.Length != 6
            || parts[1] != "argon2id"
            || parts[2] != $"v={Argon2Version}"
            || !TryParseParams(parts[3], out var memoryKb, out var iterations, out var parallelism)
            || !TryDecodeBase64NoPadding(parts[4], out var salt)
            || !TryDecodeBase64NoPadding(parts[5], out var expected)
            || salt.Length == 0
            || expected.Length == 0)
        {
            return false;
        }

        var actual = ComputeArgon2Id(password, salt, memoryKb, iterations, parallelism, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static bool VerifyLegacyPbkdf2(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 3
            || !int.TryParse(parts[0], out var iterations)
            || iterations <= 0
            || !TryDecodeBase64(parts[1], out var salt)
            || !TryDecodeBase64(parts[2], out var expected)
            || salt.Length == 0
            || expected.Length == 0)
        {
            return false;
        }

        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static byte[] ComputeArgon2Id(string password, byte[] salt, int memoryKb, int iterations, int parallelism, int outputLength)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = memoryKb,
            Iterations = iterations,
            DegreeOfParallelism = parallelism
        };
        return argon2.GetBytes(outputLength);
    }

    private static bool TryParseParams(string segment, out int memoryKb, out int iterations, out int parallelism)
    {
        memoryKb = 0;
        iterations = 0;
        parallelism = 0;

        foreach (var pair in segment.Split(','))
        {
            var kv = pair.Split('=');
            if (kv.Length != 2 || !int.TryParse(kv[1], out var val) || val <= 0)
                return false;

            switch (kv[0])
            {
                case "m" when memoryKb == 0: memoryKb = val; break;
                case "t" when iterations == 0: iterations = val; break;
                case "p" when parallelism == 0: parallelism = val; break;
                default: return false;
            }
        }

        // Chặn tham số DoS quá lớn nếu chuỗi hash bị giả mạo
        return memoryKb is > 0 and <= 262_144
            && iterations is > 0 and <= 32
            && parallelism is > 0 and <= 16;
    }

    private static string EncodeBase64NoPadding(byte[] data) =>
        Convert.ToBase64String(data).TrimEnd('=');

    private static bool TryDecodeBase64NoPadding(string value, out byte[] bytes)
    {
        var padded = (value.Length % 4) switch
        {
            2 => value + "==",
            3 => value + "=",
            0 => value,
            _ => null
        };
        if (padded is null)
        {
            bytes = [];
            return false;
        }
        return TryDecodeBase64(padded, out bytes);
    }

    private static bool TryDecodeBase64(string value, out byte[] bytes)
    {
        var buffer = new byte[value.Length];
        if (!Convert.TryFromBase64String(value, buffer, out var written))
        {
            bytes = [];
            return false;
        }
        bytes = buffer[..written];
        return true;
    }
}
