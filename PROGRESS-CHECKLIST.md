# HeritageTrail — Bảng Theo Dõi Tiến Độ Hoàn Thiện eProject

> **Đối chiếu giữa:** Yêu cầu đề bài & Checklist 68 mục trong `heritagetrail-eproject.zip` (`01-PROJECT-BRIEF.md`, `02-SRS.md`, `04-PLAN-AND-CHECKLIST.md`, `05-SUBMISSION-RULES.md`) **và** hiện trạng mã nguồn chính **ASP.NET Core MVC (.NET 9 + EF Core + SQL Server + Bootstrap 5)** tại `HeritageTrail/`.
>
> **Hạn nộp cuối:** `17/12/2026` · **Lưu ý quan trọng:** Chỉ được nộp **1 lần duy nhất** bằng 1 file ZIP.

---

## Tổng quan nhanh

| Nhóm công việc | Đã xong | Cần làm / Bổ sung | Ghi chú |
|---|---:|---:|---|
| 1. Nền tảng, Build & Giao diện chung | 6 | 3 | Đã chạy `.NET 9`, xong Design System + Layout + Home |
| 2. Module Người dùng (Guest & User) | 7 | 6 | Thiếu: Invite friend, My Queries, Form đăng ký đủ trường |
| 3. Module Quản trị (Admin) | 8 | 6 | Thiếu: EditSite, RelatedSites, Other Locations, Reply Query |
| 4. Dữ liệu mẫu (Seed) & Bảo mật | 2 | 4 | Cần nâng lên `>= 20` di sản, `>= 8` sự kiện, `>= 30` ảnh |
| 5. Tài liệu nộp & Báo cáo (eProject) | 0 | 15 | 13 mục báo cáo + Installation Guide + Tài khoản đăng nhập |
| 6. Status Report & Đóng gói nộp cuối | 0 | 7 | 2 Status Mail + Feedback Form + 1 file ZIP duy nhất |

---

## 1. Nền tảng, Design System & Giao diện chung

- [x] Khởi tạo dự án ASP.NET Core MVC + EF Core + SQL Server + ASP.NET Identity
- [x] Chỉnh `HeritageTrail.csproj` về `.NET 9.0` và build thành công (`0 Warning, 0 Error`)
- [x] Tạo & lưu Design System bằng `ui-ux-pro-max` (`design-system/heritagetrail/MASTER.md`, `pages/home.md`)
- [x] Thiết kế lại Layout chung (`Views/Shared/_Layout.cshtml`) dùng **Bootstrap 5** với **đúng 7 menu theo thứ tự**: `Home`, `Heritage Sites`, `Explore`, `About us`, `Events`, `Gallery`, `REGISTER`
- [x] Thiết kế lại Trang chủ (`Views/Home/Index.cshtml`) đầy đặn 6 khối, không để khoảng trống lớn
- [x] Áp dụng bảng màu & biến Bootstrap 5 mới vào `wwwroot/css/site.css`
- [x] **Đồng bộ giao diện Bootstrap 5** cho các trang con (`HeritageSites`, `Explore`, `Events`, `Gallery`, `About`, `Account`, `Admin`) theo `MASTER.md`
- [ ] **Bổ sung comment cho mọi khối code** và giải thích logic phức tạp (Standards plan bắt buộc của đề)
- [ ] **Kiểm thử responsive** trên mobile (`375px`), tablet (`768px`), desktop (`1440px`)

---

## 2. Module Người dùng (Guest & User)

### Đã có cơ bản
- [x] Đăng ký, Đăng nhập, Đăng xuất, Đổi mật khẩu, Quên & Đặt lại mật khẩu (`AccountController`)
- [x] Cập nhật hồ sơ cá nhân (`Account/Profile`)
- [x] Danh sách Di sản, tìm kiếm theo từ khoá, lọc theo danh mục (`HeritageSites/Index`)
- [x] Trang `Explore` lọc di sản + khung bản đồ (`Explore/Index`)
- [x] Danh sách & chi tiết Sự kiện + nút `I'm interested` cho User đăng nhập (`EventsController`)
- [x] Trang `Gallery` công khai (`Gallery/Index`)
- [x] Trang `About us` và form gửi `ContactQuery` (`AboutController`)

### Cần làm / Bổ sung (Ưu tiên: Phải có)
- [x] **Mở rộng form Đăng ký (`Register`)** thêm thông tin cá nhân & nghề nghiệp theo đề: *Số điện thoại, Ngày sinh, Nghề nghiệp, Cơ quan/Tổ chức* (FR-01)
- [x] **Chi tiết Di sản đủ đúng 5 trường bắt buộc** (FR-07):
  - `Site Name`, `Location`, `Historical Background` (tách riêng), `Architecture and Significance` (tách riêng), **Danh sách di sản liên quan (`RelatedSites`) kèm ảnh**
- [x] **Chức năng Mời bạn bè qua Email (`Invite a friend`)** (FR-08 / UC09):
  - User đăng nhập nhập 1 hoặc nhiều email + lời nhắn ngay từ trang chi tiết di sản -> gửi mail kèm tên & link di sản -> lưu log (`Sent`/`Failed`) vào DB
- [x] **Trang `My Queries`** (FR-09 / UC10): User đăng nhập xem danh sách câu hỏi đã gửi và đọc câu trả lời chính thức từ Admin
- [x] **Hiển thị `Other Heritage Locations`** (kèm ảnh) trên trang Heritage Sites
- [x] **Phân trang (Pagination)** cho trang danh sách di sản (`HeritageSites/Index`) và `Explore`
- [x] **Tách `Contact Us` thành trang riêng** & đảm bảo `About us` hiển thị đủ **6 mục con** (*What we do, Our mission, Our team, Our achievements, Our supporters, Read About us*)

---

## 3. Module Quản trị (Admin — `/Admin`)

### Đã có cơ bản
- [x] Phân quyền chặt `[Authorize(Roles = "Admin")]` trên `AdminController`
- [x] Dashboard thống kê tổng quan (`Admin/Index`)
- [x] CRUD Danh mục + lịch sử hoạt động + xuất CSV (`Admin/Categories`, `CategoryHistory`)
- [x] Thêm & Xoá Di sản (`Admin/CreateSite`, `DeleteSite`)
- [x] CRUD Sự kiện (`Admin/Events`, `CreateEvent`, `EditEvent`, `DeleteEvent`)
- [x] Xem & xuất CSV danh sách User quan tâm Sự kiện (`Admin/EventInterests`)
- [x] Xem danh sách thành viên (`Admin/Members`)
- [x] Quản lý ảnh Gallery cơ bản & sửa nội dung About (`Admin/GalleryManage`, `Admin/About`)

### Cần làm / Bổ sung (Ưu tiên: Phải có -> Nên có)
- [x] **Sửa Di sản (`EditSite`)** + cho phép chọn **Di sản liên quan (`RelatedSites`)** + chuyển xoá sang **Soft Delete** (`IsDeleted`) (FR-12)
- [x] **Upload ảnh thực tế (`IFormFile`)** qua `LocalImageStorageService` cho Di sản, Sự kiện, Gallery — giới hạn `<= 5MB`, chỉ nhận `.jpg`, `.png`, `.webp`
- [x] **Admin CRUD `Other Heritage Locations`** (địa điểm di sản khác gắn với tổ chức, có ảnh) (UC15)
- [x] **Admin sửa đủ 6 mục con của `About us` và trang `Contact us`** (FR-13 / UC16)
- [x] **Admin trả lời Query bằng nội dung thực tế** (lưu câu trả lời, thời gian, người trả lời, đổi trạng thái `Replied`) thay vì chỉ bấm `MarkReplied` (FR-09 / UC20)
- [ ] *(Nên có)* **Khoá / Mở khoá tài khoản thành viên** trên trang `Admin/Members` (FR-16)
- [ ] *(Nếu còn thời gian)* Gửi email thông báo tự động khi Admin trả lời Query; nhúng bản đồ thực (Leaflet / Google Maps) cho trang `Explore`

---

## 4. Dữ liệu mẫu (Seed), Bảo mật & Kiểm thử

- [x] Băm mật khẩu an toàn (ASP.NET Identity PasswordHasher) & chống CSRF (`[ValidateAntiForgeryToken]`)
- [x] Seed sẵn tài khoản Admin mẫu (`admin@heritagetrail.local`) và dữ liệu ban đầu (`DbInitializer.cs`)
- [x] **Cập nhật Seed đủ số lượng theo đề bài**:
  - Đúng **6 danh mục**: `Forts`, `Palaces`, `Museums`, `Temples`, `Monuments`, `Others`
  - Tối thiểu **20 di sản** (có đủ Historical Background, Architecture & Significance, ảnh, liên kết di sản liên quan)
  - Tối thiểu **8 sự kiện** chia đủ **4 loại Our Programmes** (*Heritage Awareness, Cultural Activities, Exhibitions, Heritage Walks*)
  - Tối thiểu **30 ảnh** trong Gallery
- [x] **Kiểm thử luồng nghiệp vụ đầy đủ** cho 3 vai trò: `Guest`, `User`, `Admin` (ghi nhận & sửa lỗi theo Bugs List)
- [ ] **Sao lưu cơ sở dữ liệu** (`.bak` hoặc script `.sql` đầy đủ schema + dữ liệu mẫu) để đưa vào gói nộp bài
- [ ] **Đổi mật khẩu demo / cấu hình SMTP thật hoặc ghi rõ hướng dẫn cấu hình** trước khi nộp

---

## 5. Bộ Tài liệu Dự án Bắt buộc (15 mục theo `05-SUBMISSION-RULES.md`)

- [ ] 01. Certificate of Completion & Table of Contents
- [ ] 02. Problem Definition
- [ ] 03. Customer Requirement Specification (SRS)
- [ ] 04. Project Plan
- [ ] 05. E-R Diagrams (sơ đồ thực thể liên kết theo SQL Server DB thực tế)
- [ ] 06. Algorithms (tìm kiếm/lọc di sản, phân quyền Admin/User, gửi mail mời bạn bè)
- [ ] 07. GUI Standards Document (có thể trích trực tiếp từ `design-system/heritagetrail/MASTER.md`)
- [ ] 08. Interface Design Document (kèm wireframe / ảnh chụp màn hình)
- [ ] 09. Task Sheet
- [ ] 10. Project Review and Monitoring Report
- [ ] 11. Unit Testing Check List (đã điền kết quả Pass/Fail)
- [ ] 12. Final Check List
- [ ] 13. Hướng dẫn sử dụng (User Guide)
- [ ] 14. Installation Guide (hướng dẫn cài `.NET 9`, SQL Server, chạy `dotnet run`)
- [ ] 15. Tài liệu thông tin đăng nhập (tài khoản Admin, User mẫu, chuỗi kết nối DB)

---

## 6. Báo cáo Tiến độ & Đóng gói Nộp cuối

- [ ] Gửi **Status Report 1** (tiêu đề bắt đầu bằng `STATUS:`, kèm file ZIP minh chứng)
- [ ] Gửi **Status Report 2** (trước hạn nộp 3 ngày — khoảng `14/12`, tiêu đề `STATUS:`, kèm ZIP minh chứng)
- [ ] Điền đầy đủ **Feedback Form** (`spec/eProject_Feeback_Form.xls` trong file zip gốc)
- [ ] Gom **1 file ZIP duy nhất** gồm: mã nguồn sạch (xoá `bin/`, `obj/`), bộ tài liệu, DB backup, Feedback form
- [ ] Đặt tên file ZIP đúng quy ước: `Batch_Group_HeritageTrail.zip`
- [ ] Chạy thử lại toàn bộ file ZIP trên thư mục/máy sạch theo đúng `Installation Guide`
- [ ] Gửi bài nộp cuối (tiêu đề `PROJECT SUBMISSION:`) — **chỉ được nộp 1 lần duy nhất**
