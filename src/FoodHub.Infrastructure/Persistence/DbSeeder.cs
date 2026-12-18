using FoodHub.Application.Abstractions;
using FoodHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Infrastructure.Persistence;

public static class DbSeeder
{
    public const string DefaultPassword = "123456";

    public static async Task InitializeAsync(FoodHubDbContext db, IPasswordHasher hasher, bool reset, CancellationToken ct = default)
    {
        if (reset)
            await db.Database.EnsureDeletedAsync(ct);
        await db.Database.EnsureCreatedAsync(ct);
        await SeedAsync(db, hasher, ct);
    }

    public static async Task SeedAsync(FoodHubDbContext db, IPasswordHasher hasher, CancellationToken ct = default)
    {
        if (await db.Users.AnyAsync(ct))
            return;

        var pw = hasher.Hash(DefaultPassword);

        // Quy ước đầu số mẫu chuẩn di động Việt Nam (dễ nhớ theo nhóm vai trò):
        // Chủ quán: 0901... | Khách hàng: 0911... | Shipper: 0921...
        var owner1 = new RestaurantOwner("Lê Thị Ba", "0901000001", pw);
        var comTam = new Restaurant(owner1, "Cơm Tấm Ba Tâm", "53 Phạm Hữu Lầu, P.4, TP. Cao Lãnh, Đồng Tháp");
        comTam.AddMenuItem("Cơm tấm sườn bì chả", 45_000);
        comTam.AddMenuItem("Cơm tấm sườn ốp la", 40_000);
        comTam.AddMenuItem("Canh rong biển", 10_000);
        comTam.AddMenuItem("Trà đá", 5_000);

        var owner2 = new RestaurantOwner("Phạm Văn Bảy", "0901000002", pw);
        var bunCa = new Restaurant(owner2, "Bún Cá Mỹ Tiên", "982 Phạm Hữu Lầu, P.6, TP. Cao Lãnh, Đồng Tháp");
        bunCa.AddMenuItem("Bún cá đặc biệt", 50_000);
        bunCa.AddMenuItem("Bún cá lóc", 45_000);
        bunCa.AddMenuItem("Chả cá thêm", 15_000);

        var owner3 = new RestaurantOwner("Võ Hoàng Nam", "0901000003", pw);
        var huongDongQue = new Restaurant(owner3, "Hương Đồng Quê", "462 Phạm Hữu Lầu, P.6, TP. Cao Lãnh, Đồng Tháp");
        huongDongQue.AddMenuItem("Cơm cá kho tộ", 55_000);
        huongDongQue.Close();

        db.RestaurantOwners.AddRange(owner1, owner2, owner3);
        db.Restaurants.AddRange(comTam, bunCa, huongDongQue);

        db.Customers.AddRange(
            new Customer("Nguyễn Minh An", "0911000001", pw, "783 Phạm Hữu Lầu, P.6, TP. Cao Lãnh, Đồng Tháp"),
            new Customer("Trần Gia Bình", "0911000002", pw, "36 Đường 30/4, P.1, TP. Cao Lãnh, Đồng Tháp"));

        db.Shippers.AddRange(
            new Shipper("Nguyễn Quốc Cường", "0921000001", pw),
            new Shipper("Huỳnh Tấn Dũng", "0921000002", pw));

        await db.SaveChangesAsync(ct);
    }
}
