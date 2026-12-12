# HeritageTrail — ASP.NET Core MVC (.NET 9)

Website thông tin di sản lịch sử, kiến trúc và văn hoá (**Aptech eProject**), xây dựng bằng **ASP.NET Core MVC (.NET 9.0)**, **Entity Framework Core 9 + SQL Server LocalDB**, **ASP.NET Core Identity** và **Bootstrap 5**.

---

## Yêu cầu môi trường
- **.NET 9 SDK** (hoặc mới hơn)
- **SQL Server LocalDB** (hoặc SQL Server Express)
- Visual Studio / VS Code

## Hướng dẫn chạy nhanh
```powershell
dotnet restore
dotnet run
```
Sau khi chạy, mở URL hiển thị trong terminal (ứng dụng tự động chạy EF Core Migrations và nạp dữ liệu mẫu ở lần khởi động đầu tiên).

### Tài khoản mẫu (Demo)
- **Admin:** `admin@heritagetrail.local` / `Admin@12345`
- **User:** `user@heritagetrail.local` / `User@12345`

> Đổi mật khẩu tài khoản demo trước khi triển khai thực tế.

---

## Chức năng chính
- **Trang chủ & Giao diện Bootstrap 5:** Áp dụng Design System (`design-system/heritagetrail/MASTER.md`), giữ đúng **7 menu điều hướng** (`Home`, `Heritage Sites`, `Explore`, `About us`, `Events`, `Gallery`, `REGISTER`).
- **Heritage Sites & Explore:** Duyệt theo **6 danh mục** (*Forts, Palaces, Museums, Temples, Monuments, Others*), tìm kiếm & lọc theo khu vực, phân trang server, hiển thị đủ **5 trường chi tiết** (*Site Name, Location, Historical Background, Architecture & Significance, Related Heritage Sites*), kèm mục **Other Heritage Locations**.
- **Events (Our Programmes):** 4 nhóm chương trình (*Heritage Awareness, Cultural Activities, Exhibitions, Heritage Walks*), đăng ký quan tâm (`I'm interested`) và xuất danh sách quan tâm CSV.
- **Gallery, About us (6 mục) & Contact Us:** Thư viện ảnh di sản, 6 mục giới thiệu do Admin chỉnh sửa, gửi Query và theo dõi phản hồi tại **My Queries**.
- **User Features:** Đăng ký tài khoản kèm thông tin cá nhân & nghề nghiệp, hồ sơ cá nhân, bình luận di sản, **mời bạn bè qua email (`Invite a friend`)** kèm lưu lịch sử.
- **Admin Module (`/Admin`):** Dashboard thống kê, CRUD Di sản (upload ảnh `<= 5MB`, chọn di sản liên quan, Soft Delete), CRUD Other Heritage Locations, CRUD Danh mục + lịch sử thay đổi, CRUD Sự kiện, quản lý Gallery, xem thành viên, trả lời Query và sửa nội dung About/Contact.

## Dữ liệu mẫu (Seed)
- `6` danh mục di sản chuẩn đề bài
- `21` di sản có đầy đủ lịch sử, kiến trúc, ảnh và liên kết di sản liên quan
- `10` sự kiện phủ đủ 4 nhóm *Our Programmes*
- `30` ảnh Gallery và các địa điểm *Other Heritage Locations*

## Tài liệu dự án
- [design-system/heritagetrail/MASTER.md](design-system/heritagetrail/MASTER.md) — Hệ thống thiết kế giao diện
- [docs/EPROJECT-SPEC-SUMMARY.md](docs/EPROJECT-SPEC-SUMMARY.md) — Tổng hợp đề bài, SRS & quy định nộp bài
- [PROGRESS-CHECKLIST.md](PROGRESS-CHECKLIST.md) — Bảng theo dõi tiến độ hoàn thiện
