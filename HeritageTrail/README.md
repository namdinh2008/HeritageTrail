# HeritageTrail — ASP.NET Core MVC (.NET 10)

Dự án khởi tạo mới theo định hướng BA/SRS đã thống nhất. Gồm giao diện public, Identity, phân quyền Admin/User, EF Core + SQL Server và dữ liệu mẫu.

## Yêu cầu
- .NET 10 SDK
- SQL Server hoặc SQL Server LocalDB
- Visual Studio 2026 / VS Code

## Chạy dự án
1. Giải nén project.
2. Mở terminal tại thư mục chứa `HeritageTrail.csproj`.
3. Kiểm tra connection string trong `appsettings.json`.
4. Chạy:
   ```bash
   dotnet restore
   dotnet run
   ```
5. Mở URL HTTPS/HTTP được in trong terminal.

Ứng dụng sử dụng EF Core Migrations để khởi tạo và nâng cấp database. Dữ liệu mẫu được seed ở lần chạy đầu. Khi database cũ được tạo bằng `EnsureCreated()`, ứng dụng phát hiện và khởi tạo lại database trong môi trường development để chuyển sang migration an toàn. Khi phát triển schema lâu dài, nên chuyển sang EF Core Migrations (`dotnet ef migrations add InitialCreate`, `dotnet ef database update`) thay vì tiếp tục dùng `EnsureCreated`.

## Tài khoản Admin demo
- Email: `admin@heritagetrail.local`
- Password: `Admin@12345`

**Đổi mật khẩu demo ngay khi triển khai thực tế.** Không dùng tài khoản này trên môi trường production.

## Cấu hình SQL Server
Mặc định dùng LocalDB:
```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HeritageTrailDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```
Nếu dùng SQL Server Express, đổi thành ví dụ:
`Server=localhost\\SQLEXPRESS;Database=HeritageTrailDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

## Chức năng hiện có
- Home: banner, featured heritage sites, upcoming events.
- Heritage Sites: listing, search, category filter, detail, comments; user xoá bình luận của mình, Admin có thể xoá bình luận.
- Explore: map placeholder + danh sách lọc theo tên/danh mục.
- Events: listing, search, detail, toggle interest (đăng nhập).
- Gallery: hiển thị gallery.
- About & Contact: nội dung giới thiệu và lưu contact query.
- Account: register, login, remember me, logout.
- Admin: dashboard, danh sách/thêm/xoá di sản, danh sách sự kiện, truy vấn và đánh dấu Replied.

## Phần cần cấu hình/phát triển tiếp
- Google Maps API / toạ độ marker và bộ lọc khoảng cách cho Explore.
- Email provider: xác nhận email, reset password và gửi phản hồi contact.
- CRUD đầy đủ Events/Gallery/Categories, quản lý profile, upload ảnh qua service.
- CRUD và quản lý nội dung admin nâng cao, audit/activity history, export CSV.
- Validation, logging, test, bảo mật và UI polish trước khi deploy.

## Lưu ý kỹ thuật
- `EnsureCreated()` phù hợp cho bản demo/khởi tạo nhanh, không tự nâng cấp schema của database hiện hữu. Nếu thay đổi model sau này, dùng migrations hoặc tạo lại database dev.
- Ảnh mẫu lấy từ URL Unsplash nên cần Internet để tải. Có thể thay bằng ảnh local.
- Chưa cấu hình SMTP; hệ thống không gửi email thực tế.
