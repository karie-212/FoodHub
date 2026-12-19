<!--
Hướng dẫn điền PR (dành cho thành viên & AI agent) — XÓA toàn bộ các khối comment hướng dẫn khi hoàn thiện PR:
- Tiêu đề PR: `<type>(<scope>): <mô tả ngắn>` (≤ 72 ký tự; vd: `feat(customer): add Cart and Order customer domain rules`).
- Viết tiếng Việt rõ ràng, súc tích, không dùng emoji, không chèn mã task/checklist nội bộ trừ khi được yêu cầu.
- Giữ tổng độ dài gọn (~15-25 dòng); không kể lại từng dòng diff hay liệt kê thừa mọi file.
- Trung thực số liệu: chỉ tick `[x]` và ghi kết quả lệnh build/test đã thực sự chạy; phần chưa chạy để `[ ]` kèm "(chưa chạy)".
- Xoá dòng gạch đầu dòng mẫu không dùng đến; giữ nguyên các mục chính (What, Why, How, Scope & Impact, Testing).
-->

## What
<!-- 1-2 câu ngắn: PR này thêm, sửa hoặc xoá gì.
Vd: "Cài đặt logic thêm/sửa/xoá món trong giỏ hàng (Cart) và tạo đơn hàng từ giỏ (Order.Customer)." -->

## Why
<!-- 1-2 câu ngắn: vấn đề cần giải quyết hoặc luật nghiệp vụ phải đảm bảo.
Vd: "Đảm bảo mỗi đơn chỉ gồm món của 1 quán (R1) và mã giao hàng 6 số chỉ khách hàng xem được (R3)." -->

## How
<!-- 3-5 gạch đầu dòng ngắn gọn, nhóm theo ý chính (không dump diff từng file):
- Hành vi / class / endpoint / cấu hình DB chính đã thêm hoặc sửa.
- Cách xử lý biên, bảo mật hoặc concurrency (nếu có).
- Phạm vi chưa làm trong PR này (ghi 1 dòng để reviewer khỏi thắc mắc). -->
- 
- 

## Scope & Impact
<!-- Chọn đúng 1 ô. Nếu có sửa file dùng chung thì nêu rõ tên file và lý do. -->
- [ ] Chỉ sửa các file thuộc phân hệ của mình.
- [ ] Có sửa file khung dùng chung: `<tên file> - <lý do>`

## Testing
<!-- Chỉ ghi kết quả thực tế đã chạy. Nếu PR có thêm/sửa API, nêu ngắn gọn luồng đã thử trên Scalar UI (cả luồng đúng lẫn mã lỗi). -->
- [ ] `dotnet build FoodHub.slnx --configuration Release`: `...`
- [ ] `dotnet test FoodHub.slnx --configuration Release`: `...`
- [ ] Test tay trên Scalar UI (`/scalar/v1`): `...`

## Before Requesting Review
<!-- Tự rà trước khi nhờ đồng đội Approve: -->
- [ ] Tiêu đề đúng chuẩn `<type>(<scope>): <mô tả ngắn>` (≤ 72 ký tự).
- [ ] Không commit `.env`, `SecretKey` thật, log hoặc file rác.
- [ ] Không để code comment nháp/debug thừa.
- [ ] Đã đọc lại tab **Files changed** và chờ **CI (`build-and-test`) xanh** + **≥ 1 Approve** mới Merge.
