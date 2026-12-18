<div align="center">

# FoodHub

**Hệ thống đặt và giao món ăn trực tuyến - Khách hàng · Quán ăn · Shipper · Quản trị viên**<br />
Môn Phát triển phần mềm hướng đối tượng - IN421104 · Trường Đại học Đồng Tháp · Năm học 2026-2027

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet&logoColor=white" alt=".NET" />
  <img src="https://img.shields.io/badge/C%23-13-239120?style=flat&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/PostgreSQL-16-4169E1?style=flat&logo=postgresql&logoColor=white" alt="PostgreSQL" />
  <img src="https://img.shields.io/badge/Docker-2496ED?style=flat&logo=docker&logoColor=white" alt="Docker" />
</p>

</div>

---

## Giới thiệu

**FoodHub** là hệ thống backend đặt và giao món ăn trực tuyến kết nối **4 vai trò**: **Khách hàng (`Customer`)**, **Chủ quán (`RestaurantOwner`)**, **Người giao hàng (`Shipper`)** và **Quản trị viên (`Admin`)**.

Quán mới đăng ký được Admin duyệt mở bán -> Khách chọn món từ thực đơn, áp mã giảm giá và đặt đơn COD -> Quán tiếp nhận và chế biến -> Shipper nhận đơn (tối đa 2 đơn song song), lấy hàng và giao tận nơi -> Khách đọc **mã xác nhận 6 chữ số** để Shipper nhập hoàn tất đơn -> Khách có thể xem nhật ký trạng thái, đánh giá 2 chiều hoặc gửi khiếu nại trong 24 giờ.

Dự án áp dụng **Clean Architecture 4 tầng** kết hợp **Rich Domain Model**, **Strategy / Template Method / Factory / State**, **CQRS**, **JWT + Refresh Token Rotation** và **227 kiểm thử tự động** (`201 Unit + 26 PostgreSQL Integration`, `151 bước E2E`).

---

## 3 ràng buộc nghiệp vụ cốt lõi

| Mã | Ràng buộc | Ý nghĩa & Vị trí kiểm soát trong Domain |
|:---:|---|---|
| **R1** | Mỗi đơn chỉ gồm món của **một quán** | Một đơn hàng chỉ do một quán chế biến để shipper lấy hàng tại một điểm duy nhất (`Cart.AddItem()`, `Order.CreateFrom()`), hỗ trợ `replaceCart=true` để đổi quán. |
| **R2** | Shipper giữ tối đa **2 đơn** cùng lúc | Đếm các đơn đang hoạt động (`Preparing`, `ReadyForPickup`, `Delivering`) không vượt quá 2 (`Shipper.CanAcceptOrder()`, `Order.AssignShipper()`), kết hợp khoá lạc quan kép `Version`. |
| **R3** | Khách đọc **mã 6 số** xác nhận giao hàng | Sinh ngẫu nhiên an toàn khi tạo đơn (`Order.GenerateDeliveryCode()`), chỉ hiển thị cho khách đặt đơn (`Order.GetDeliveryCodeFor()`) và tự đánh dấu thất bại sau 5 lần nhập sai (`Order.ConfirmDelivery()`). |

---

## Kiến trúc & Công nghệ

| Tầng | Công nghệ / Trách nhiệm |
|---|---|
| **`src/FoodHub.Domain`** | C# 13, Rich Domain Model **0 gói NuGet ngoài** (Entities, `Restaurant.BuildSlug`, `partial Order`, `DiscountPolicy`, `OrderDispute`, `Guard.Phone`, 8 Repository Interfaces) |
| **`src/FoodHub.Application`** | CQRS - Commands, Queries, Handlers (`HandleAsync`), DTOs (`Common/MenuItemDto`, `RestaurantLookup`, `OrderDto` ẩn mã 6 số), phân quyền & cô lập IDOR (`404`) |
| **`src/FoodHub.Infrastructure`** | EF Core 10, PostgreSQL 16 (`Npgsql`, 13 bảng TPH, `UNIQUE Slug`), Optimistic Concurrency (`Version`), Argon2id (`19 MiB, 2 vòng`), HS256 JWT, `DbSeeder` |
| **`src/FoodHub.API`** | ASP.NET Core 10 Web API (11 Controllers · 67 API + `/healthz`), `{idOrSlug}` route, `partial AdminController`, Scalar OpenAPI (`/scalar/v1`), RateLimit `429`, CORS (`+X-Total-Count`), RFC 7807 `ExceptionHandler` |
| **`tests/FoodHub.Tests`** | xUnit, Moq, FluentAssertions, `WebApplicationFactory` - **201 Unit Tests** + **26 PostgreSQL Integration Tests** + **151 bước E2E** (`scripts/demo-flow.ps1`) |

---

## Cấu trúc thư mục

```text
FoodHub/
├── .github/workflows/ci.yml              # CI tự động build Release + Unit + Integration (PostgreSQL)
├── src/                                  # 4 tầng Clean Architecture
│   ├── FoodHub.Domain/                   # Entities, Guard, Exceptions, Repository Interfaces
│   ├── FoodHub.Application/              # Use cases: Commands, Queries, Handlers, DTOs
│   ├── FoodHub.Infrastructure/           # EF Core DbContext, Configurations, Repositories, Security
│   └── FoodHub.API/                      # Controllers, ExceptionHandler, Program.cs, Dockerfile
├── tests/
│   └── FoodHub.Tests/                    # Kiểm thử tự động (Domain, Application, Infrastructure, Integration)
├── scripts/
│   └── demo-flow.ps1                     # Kịch bản kiểm chứng E2E 151 bước qua HTTP thật
├── docker-compose.yml                    # Chạy trọn bộ API (8089) + PostgreSQL 16 (5435)
├── FoodHub.slnx
└── README.md
```

---

## Phân công nhiệm vụ (3 thành viên · 18 PRs cân bằng 6-6-6)

Cơ chế **0% Git Conflict:** tách `partial class Order` (4 file), `partial class AdminController` (3 file), `partial static TestData` (4 file), đặt `MenuItemDto` ở `Common/` và tự quét DI mọi `*Handler` trong `Program.cs` - các thành viên **không sửa chéo file của nhau**.

### A - Khung, Khách hàng & Admin Tài khoản/Quán (R1, R3, QT10, QT12)
- **Khung & Domain:** Clean Architecture, EF Core 13 bảng, `Guard.Phone`, Auth/JWT/Argon2id/Refresh Rotation, `Cart.cs`, `Order.Customer.cs`, `Admin.cs`, `User.Lock/Unlock`, `Restaurant.BuildSlug/Approve/Reject`.
- **Application + API:** `Auth/*`, `Customers/*` (`{idOrSlug}/menu|reviews`), `Orders/*`, `Admin/*` + `AuthController`, `RestaurantsController`, `CartController`, `OrdersController`, `AdminController.cs`.
- **Kiểm thử:** **93 Unit Tests** (6 PRs).

### B - Quán ăn, Voucher Strategy & Đánh giá (QT05, QT09)
- **Domain:** `MenuItem.cs`, `Order.Restaurant.cs` (`Accept/Reject/MarkReady`), `DiscountPolicy.cs` (Strategy/Template/Factory), `Voucher.cs`, `Review.cs`.
- **Application + API:** `Restaurants/*`, `Vouchers/*`, `Reviews/*`, `Statistics/*` + `MyRestaurantController`, `VouchersController`, `AdminController.Moderation.cs`.
- **Kiểm thử:** **48 Unit Tests** + kịch bản E2E `scripts/demo-flow.ps1` (151 bước) (6 PRs).

### C - Shipper, Timeline, Khiếu nại & Dashboard (R2, R3, QT11)
- **Domain:** `Shipper.cs` (R2), `Order.Shipper.cs` (`AssignShipper`, `ConfirmPickup`, `ConfirmDelivery` R3, `ReportFailure`), `OrderStatusHistory.cs`, `OrderDispute.cs` (24h, `Version`).
- **Application + API:** `Shippers/*`, `GetOrderTimelineQuery`, `Disputes/*`, `GetAdminDashboardQuery` + `ShipperController`, `OrderTimelineController`, `DisputesController`, `AdminController.Operations.cs`.
- **Kiểm thử:** **60 Unit Tests** + **26 PostgreSQL Integration Tests** (`ApiFlowTests` + `Phase2FlowTests`) (6 PRs).

### Quy ước mã lỗi nghiệp vụ chính (`DomainException.Code`)

| Mã lỗi (`Code`) | HTTP | Khi nào sử dụng? | TV |
|---|:---:|---|:---:|
| `CART_DIFFERENT_RESTAURANT` / `ORDER_MULTIPLE_RESTAURANTS` | `400` | R1: Trộn món từ 2 quán khác nhau | A |
| `RESTAURANT_NOT_APPROVED` / `RESTAURANT_CLOSED` / `MENU_ITEM_UNAVAILABLE` | `400` | Quán chưa duyệt, đang đóng cửa hoặc món bị ẩn | A, B |
| `SHIPPER_LIMIT_REACHED` / `ORDER_ALREADY_TAKEN` | `409` | R2: Shipper giữ đủ 2 đơn active hoặc đơn đã có người nhận | C |
| `VOUCHER_ALREADY_USED` / `VOUCHER_USAGE_LIMIT_REACHED` / `VOUCHER_EXPIRED` | `409`/`400` | Vi phạm lượt dùng, mỗi khách 1 lần hoặc hạn voucher | B |
| `ORDER_ALREADY_REVIEWED` / `ORDER_ALREADY_DISPUTED` | `409` | Đánh giá hoặc khiếu nại trùng trên cùng 1 đơn | B, C |
| `DISPUTE_WINDOW_EXPIRED` / `REFUND_EXCEEDS_ORDER_TOTAL` / `DISPUTE_HANDLED_BY_OTHER_ADMIN` | `400`/`409` | Quá 24h, hoàn quá tổng đơn hoặc Admin khác đang giữ | C |
| `ACCOUNT_LOCKED` / `CANNOT_LOCK_ADMIN` | `403`/`400` | Tài khoản bị khoá hoặc cố khoá tài khoản Admin | A |
| `CONCURRENT_UPDATE` / `TOO_MANY_REQUESTS` | `409`/`429` | Xung đột `Version` đồng thời hoặc vượt ngưỡng Rate Limit | Chung |
| `INVALID_ORDER_STATUS` / `NOT_YOUR_ORDER` / `VALIDATION_ERROR` | `400` | Sai trạng thái, sai chủ sở hữu hoặc dữ liệu/SĐT VN không hợp lệ | Chung |

---

## Cài đặt và chạy dự án

### Cách 1: Chạy trực tiếp trên máy (`.NET 10 SDK` + Postgres Docker)

```powershell
# 1. Clone repo và tạo tệp .env cục bộ (không commit .env)
git clone https://github.com/karie-212/FoodHub.git
cd FoodHub
Copy-Item .env.example .env

# 2. Bật PostgreSQL 16 trên Docker (cổng 5435)
docker compose up -d postgres

# 3. Lưu chuỗi kết nối vào user-secrets (chỉ làm 1 lần trên máy)
dotnet user-secrets set "ConnectionStrings:FoodHub" `
  "Host=localhost;Port=5435;Database=foodhub_oosd;Username=postgres;Password=doi-mat-khau-nay" `
  --project src/FoodHub.API

# 4. Biên dịch và chạy API
dotnet build FoodHub.slnx
dotnet run --project src/FoodHub.API
```

Mở **http://localhost:5144/scalar/v1** -> gọi `POST /api/auth/login` -> copy `accessToken` -> dán vào mục **Authentication -> Bearer Token** (hoặc chạy trực tiếp bằng [`src/FoodHub.API/FoodHub.API.http`](src/FoodHub.API/FoodHub.API.http)).

#### Xác thực JWT & Refresh Token hoạt động thế nào?
1. `POST /api/auth/login` (hoặc đăng ký) trả về **`accessToken`** (JWT HS256, 15 phút, `ClockSkew = 0`) và **`refreshToken`** (7 ngày, lưu băm SHA-256).
2. Mọi request gửi header `Authorization: Bearer <accessToken>`. `OnTokenValidated` kiểm tra lại `user.IsLocked` trên từng request để khoá tài khoản có hiệu lực tức thì.
3. Gọi `POST /api/auth/refresh` sẽ xoay vòng token (dùng 1 lần); nếu phát hiện dùng lại token cũ sẽ tự thu hồi toàn bộ phiên của user.
4. Khoá ký `Jwt:SecretKey` (>= 32 ký tự) đã có sẵn giá trị dev trong `appsettings.Development.json`; khi chạy Docker hoặc triển khai thật, cấu hình qua `.env` hoặc `user-secrets` - **tuyệt đối không commit khoá thật lên Git**.

### Cách 2: Chạy trọn bộ bằng Docker Compose

```powershell
Copy-Item .env.example .env
docker compose up -d --build
```

Mở **http://localhost:8089/scalar/v1** · Healthcheck: **http://localhost:8089/healthz** · Tắt container: `docker compose down`.

### Chạy kiểm thử tự động

```powershell
# 201 Unit Tests (không cần PostgreSQL)
dotnet test FoodHub.slnx --filter "FullyQualifiedName!~Integration"

# Toàn bộ 227 Tests (cần PostgreSQL Docker đang chạy)
dotnet test FoodHub.slnx

# E2E 151 bước qua HTTP thật (cổng 5144 hoặc thêm -BaseUrl http://localhost:8089 nếu chạy Docker)
.\scripts\demo-flow.ps1
```

---

## Tài khoản & Voucher mẫu (mật khẩu chung: `123456`)

| Vai trò | Số điện thoại (chuẩn VN) | Thông tin mẫu |
|---|---|---|
| **Quản trị viên (`Admin`)** | `0909000001` | Quản trị viên FoodHub |
| **Chủ quán (`RestaurantOwner`)** | `0901000001` · `0901000002` · `0901000003` · `0901000004` | Lê Thị Ba (*Cơm Tấm Ba Tâm* · `com-tam-ba-tam`), Phạm Văn Bảy (*Bún Cá Mỹ Tiên* · `bun-ca-my-tien`), Võ Hoàng Nam (*Hương Đồng Quê* · `huong-dong-que`, đang đóng), Đặng Thu Hà (*Quán Chay Tịnh Tâm* · `quan-chay-tinh-tam`, `PendingApproval`) |
| **Khách hàng (`Customer`)** | `0911000001` · `0911000002` | Nguyễn Minh An, Trần Gia Bình |
| **Shipper (`Shipper`)** | `0921000001` · `0921000002` | Nguyễn Quốc Cường, Huỳnh Tấn Dũng |

- **Voucher mẫu:** `FOODHUB10` (toàn sàn - giảm 10%, trần 30.000đ, đơn từ 40.000đ) · `COMTAM15K` (riêng *Cơm Tấm Ba Tâm* - giảm 15.000đ, đơn từ 45.000đ).

---

## Nhóm thực hiện

| Thành viên | MSSV | Phân hệ đảm nhiệm |
|---|---|---|
| **Trần Thái Kiệt** *(Nhóm trưởng)* | `0024418950` | Khung nền tảng, Khách hàng & Admin tài khoản/quán (`A`) |
| **Hồ Trí Dũng** | `0024418332` | Quán ăn, Voucher Strategy, Đánh giá & Thống kê (`B`) |
| **Lê Thị Kim Xoàn** | `0024419414` | Shipper, Timeline, Khiếu nại, Dashboard & Integration Tests (`C`) |

**Lớp:** ĐHCNTT24A-CS · **Trường:** Đại học Đồng Tháp · **GVHD:** ThS. Nguyễn Tuấn Kiệt
