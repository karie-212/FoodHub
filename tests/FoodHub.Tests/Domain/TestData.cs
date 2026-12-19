using FoodHub.Domain.Entities;

namespace FoodHub.Tests.Domain;

internal static partial class TestData
{
    private static int _phoneSequence;

    public static string NextPhone() =>
        $"091{(Interlocked.Increment(ref _phoneSequence) % 9_000_000) + 1_000_000:D7}";

    public static Restaurant Restaurant(string name = "Quán A")
    {
        var owner = new RestaurantOwner("Chủ " + name, NextPhone(), "hash");
        return new Restaurant(owner, name, "Địa chỉ " + name);
    }

    public static Customer Customer() =>
        new("Khách", NextPhone(), "hash", "Địa chỉ khách");

    public static Shipper Shipper() =>
        new("Shipper", NextPhone(), "hash");
}
