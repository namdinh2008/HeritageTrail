# HeritageTrail eProject — Tổng Hợp Đầy Đủ Đề Bài, SRS & Quy Định Nộp Bài

> **Tài liệu lưu trữ vĩnh viễn** tổng hợp toàn bộ nội dung từ gói `heritagetrail-eproject.zip` để bạn có thể yên tâm xoá file zip gốc mà không mất bất kỳ yêu cầu nào của đề bài.
> Các file biểu mẫu gốc của Aptech (`eProject_Feeback_Form.xls`, `eProject_Status_ReportV1.xls`, đề gốc `.doc`/`.docx`, `Readme`) đã được giữ nguyên bản tại thư mục [`docs/spec/`](spec/).

---

## 1. Thông tin chung & Quy tắc bắt buộc từ đề

- **Tên dự án:** HeritageTrail — Website cung cấp thông tin di sản lịch sử, kiến trúc, văn hoá và các chương trình cộng đồng.
- **Số thành viên:** 1 người làm · **Hạn nộp cuối:** `17/12/2026`.
- **Công nghệ dự án chính hiện tại:** ASP.NET Core MVC (`.NET 9.0`) + EF Core 9 + SQL Server LocalDB (`HeritageTrailDb`) + ASP.NET Identity + Bootstrap 5.
- **7 Quy tắc cứng của đề bài:**
  1. **Standards Plan:** Mọi khối code phải có comment; logic phức tạp phải có giải thích/tài liệu; backup DB hằng ngày.
  2. **Menu trang chủ đúng 7 mục, đúng thứ tự:** `Home`, `Heritage Sites`, `Explore`, `About us`, `Events`, `Gallery`, `REGISTER`. Giao diện không để khoảng trống lớn (`Login` cạnh `REGISTER`, `Contact us` trong About/Footer).
  3. **2 Module phân quyền rõ ràng:** `ADMIN` (quản trị nội dung) và `USER` (xem, đăng ký, gửi query, gửi interest, mời bạn bè qua email). User tuyệt đối không sửa được nội dung quản trị.
  4. **Thông tin 1 di sản gồm đúng 5 trường:** `Site Name`, `Location`, `Historical Background`, `Architecture and Significance`, và **Danh sách di sản liên quan (`RelatedSites`)** kèm ảnh.
  5. **About us có 6 mục con do Admin sửa được:** `What we do`, `Our mission`, `Our team`, `Our achievements`, `Our supporters`, `Read About us`. `Contact Us` là trang riêng.
  6. **6 Danh mục di sản:** `Forts`, `Palaces`, `Museums`, `Temples`, `Monuments`, `Others`.
  7. **Our Programmes gồm 4 loại sự kiện:** `Heritage Awareness`, `Cultural Activities`, `Exhibitions`, `Heritage Walks`.

---

## 2. Danh sách 22 Use Case & 20 Yêu cầu Chức năng (SRS)

### Tác nhân
`Guest`, `User` (kế thừa Guest), `Admin`, `Email Server (SMTP)`.

### Các Use Case chính
| Mã | Use Case | Tác nhân | Mã FR | Ưu tiên |
|---|---|---|---|---|
| UC01 | Đăng ký tài khoản (Họ tên, Email, Mật khẩu, SĐT, Ngày sinh, Nghề nghiệp, Cơ quan) | Guest | FR-01 | Cao |
| UC02 | Đăng nhập, đăng xuất, quên mật khẩu | Guest, User, Admin | FR-02, FR-19 | Cao / Thấp |
| UC03 | Xem Home, About us (6 mục), Contact us | Guest, User | FR-03, FR-04 | Cao |
| UC04 | Duyệt di sản theo 6 danh mục + Other Heritage Locations | Guest, User | FR-05 | Cao |
| UC05 | Tìm kiếm & lọc di sản (Explore: từ khoá, danh mục, khu vực; phân trang) | Guest, User | FR-06 | Cao |
| UC06 | Xem chi tiết di sản (đủ 5 trường + ảnh + di sản liên quan) | Guest, User | FR-07 | Cao |
| UC07 | Xem Gallery công khai | Guest, User | FR-11 | Trung bình |
| UC08 | Xem danh sách & chi tiết Sự kiện (4 loại Our Programmes) | Guest, User | FR-10 | Cao |
| UC09 | Mời bạn bè khám phá di sản qua Email (1+ email, lời nhắn, lưu log `Sent/Failed`) | User | FR-08 | Cao |
| UC10 | Gửi Query & xem phản hồi trong `My Queries` | User | FR-09 | Cao |
| UC11 | Gửi quan tâm sự kiện (`I'm interested`, mỗi người 1 lần/sự kiện) | User | FR-10 | Cao |
| UC12 | Cập nhật hồ sơ cá nhân | User | FR-20 | Thấp |
| UC13 | Quản lý Danh mục (CRUD, không xoá khi còn di sản/sự kiện) | Admin | FR-12 | Cao |
| UC14 | Quản lý Di sản (CRUD, ảnh `<= 5MB` jpg/png/webp, chọn di sản liên quan, soft delete) | Admin | FR-12 | Cao |
| UC15 | Quản lý `Other Heritage Locations` (địa điểm khác gắn tổ chức, kèm ảnh) | Admin | FR-12 | Cao |
| UC16 | Sửa 6 mục `About us` và `Contact us` | Admin | FR-13 | Cao |
| UC17 | Quản lý Events (CRUD 4 loại chương trình) | Admin | FR-14 | Cao |
| UC18 | Quản lý Gallery (upload ảnh gắn di sản hoặc sự kiện) | Admin | FR-15 | Trung bình |
| UC19 | Xem danh sách thành viên (+ khoá/mở tài khoản) | Admin | FR-16 | Trung bình |
| UC20 | Xem và trả lời Query (lưu nội dung trả lời, đổi trạng thái `Replied`) | Admin | FR-09 | Cao |
| UC21 | Xem danh sách Interest theo từng sự kiện | Admin | FR-17 | Trung bình |
| UC22 | Dashboard thống kê | Admin | FR-18 | Thấp |

---

## 3. Thiết kế Thực thể Dữ liệu Chuẩn (Ánh xạ sang SQL Server / EF Core)

Các thực thể đầy đủ theo SRS (so với DB hiện tại của `HeritageTrail`):
- **Users (`ApplicationUser`)**: `FullName`, `Email`, `Phone`, `DateOfBirth`, `Occupation`, `Organization`, `InterestArea`, `Role`, `IsActive`.
- **Categories**: `Name` (unique), `Description`, `IsActive`.
- **HeritageSites**: `CategoryId`, `Name`, `Location`, `Province`, `ShortDescription`, `HistoricalBackground`, `ArchitectureSignificance`, `MainImageUrl`, `RelatedSites` (quan hệ N-N tự tham chiếu), `IsFeatured`, `IsPublished`, `IsDeleted` (soft delete).
- **OtherLocations**: `Name`, `Address`, `Description`, `ImageUrl`, `IsActive`.
- **Events**: `Name`, `EventType` (`Awareness | Cultural | Exhibition | HeritageWalk`), `Description`, `VenueName`, `Location`, `StartAt`, `EndAt`, `Capacity`, `ImageUrl`, `HeritageSiteId`, `Status`.
- **EventInterests**: `EventId`, `UserId` (unique cặp `EventId + UserId`), `Message`, `CreatedAt`.
- **GalleryImages**: `Title`, `Description`, `ImageUrl`, `HeritageSiteId`, `EventId`, `UploadedBy`, `CreatedAt`.
- **ContactQueries + QueryReplies**: `UserId` (nullable), `Name`, `Email`, `Subject`, `Message`, `Status` (`New | Replied`), câu trả lời của Admin (`ReplyContent`, `RepliedBy`, `RepliedAt`).
- **Invitations**: `UserId`, `HeritageSiteId`, `FriendEmail`, `Message`, `Status` (`Sent | Failed`), `SentAt`.
- **ContentPages / AboutContents**: đủ 6 mục `WhatWeDo`, `OurMission`, `OurTeam`, `OurAchievements`, `OurSupporters`, `ReadAboutUs` + `ContactUs`.

---

## 4. Yêu cầu Phi chức năng & Dữ liệu Mẫu (Seed)

- **Số lượng dữ liệu Seed tối thiểu khi nộp bài:**
  - `6` danh mục (`Forts`, `Palaces`, `Museums`, `Temples`, `Monuments`, `Others`)
  - `>= 20` di sản (có đủ lịch sử, kiến trúc, ảnh, di sản liên quan)
  - `>= 8` sự kiện (đủ 4 loại *Our Programmes*)
  - `>= 30` ảnh Gallery
- **12 Di sản mẫu tham khảo từ gói gốc (có thể bổ sung thêm 8+ di sản Việt Nam/Thế giới):**
  - *Forts:* Red Fort (Delhi), Amer Fort (Jaipur)
  - *Palaces:* Mysore Palace, Hoàng thành Huế
  - *Museums:* National Museum New Delhi
  - *Temples:* Meenakshi Amman Temple, Konark Sun Temple, Thánh địa Mỹ Sơn, Văn Miếu - Quốc Tử Giám
  - *Monuments:* Taj Mahal, Hampi
  - *Others:* Phố cổ Hội An
- **Bảo mật & Hiệu năng:** Băm mật khẩu an toàn, chống XSS & CSRF, kiểm tra role ở server cho mọi action `/Admin`, giới hạn upload ảnh `<= 5MB` (`jpg/png/webp`), phân trang server cho danh sách.
- **Ngoài phạm vi (không cần làm):** Thanh toán, bán vé online, app mobile native, đa ngôn ngữ đầy đủ, chat realtime.

---

## 5. Quy định Báo cáo & Nộp bài Chính thức (Aptech eProject)

### A. Status Report (2 lần)
- Gửi **2 báo cáo tiến độ** cách đều nhau (Mail 1 khoảng ngày 7–10; Mail 2 trước hạn nộp 3 ngày, khoảng `14/12`).
- Tiêu đề email bắt buộc bắt đầu bằng:
  - `STATUS:` (báo cáo tiến độ)
  - `DOUBT:` (thắc mắc)
  - `PROJECT SUBMISSION:` (nộp bài cuối)
- Mỗi status report gồm: tiến độ tổng thể, việc đã xong/đang làm, khó khăn, và file ZIP minh chứng (code, script DB, ảnh chụp màn hình, tài liệu) gửi qua mục Query/Status. Dùng biểu mẫu `docs/spec/eProject_Status_ReportV1.xls`.

### B. Bộ Tài liệu Dự án Bắt buộc (13 mục + Hướng dẫn & Tài khoản)
1. Certificate of Completion & Table of Contents
2. Problem Definition
3. Customer Requirement Specification (SRS)
4. Project Plan
5. E-R Diagrams
6. Algorithms (tìm kiếm/lọc, phân quyền, gửi mail mời bạn bè)
7. GUI Standards Document
8. Interface Design Document (kèm wireframe / ảnh chụp)
9. Task Sheet
10. Project Review and Monitoring Report
11. Unit Testing Check List (đã điền kết quả)
12. Final Check List
13. Hướng dẫn sử dụng (User Guide), Installation Guide và Tài liệu thông tin đăng nhập (Admin, User mẫu, chuỗi kết nối DB)

### C. Quy tắc Nộp cuối (Quan trọng!)
- Gom **1 file ZIP duy nhất** chứa: toàn bộ mã nguồn sạch (xoá `bin/`, `obj/`), bộ tài liệu, Database backup (`.bak` / `.sql`), và **Feedback Form** đã điền (`docs/spec/eProject_Feeback_Form.xls`).
- Đặt tên file ZIP thể hiện rõ **Batch, Group, Project Title** (ví dụ: `Batch_Group_HeritageTrail.zip`).
- **Mỗi nhóm chỉ được nộp MỘT LẦN DUY NHẤT** — sau khi nộp không được thêm hay đổi file. Phải test chạy lại từ file ZIP trên thư mục sạch trước khi gửi.
