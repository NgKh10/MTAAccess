# Kiến trúc MTA Access (ASP.NET Core MVC)

## 1. Tổng quan

Nền tảng: .NET 8 (LTS), ASP.NET Core MVC 8, EF Core 8, ASP.NET Core Identity 8. Ứng dụng một dự án web `MTAAccess.Web` theo mô hình **MVC + tầng dịch vụ (Service Layer)**:

```
Trình duyệt ──HTTPS/HTTP──► Middleware (tiêu đề bảo mật, lỗi, xác thực, phân quyền)
                              │
                              ▼
                     Controller (mỏng: nhận ViewModel, kiểm tra ModelState, gọi Service, PRG)
                              │
                              ▼
                     Service (quy tắc nghiệp vụ, phạm vi dữ liệu, ghi nhật ký)
                              │
                              ▼
                     ApplicationDbContext (EF Core) ──► SQL Server  hoặc  SQLite (Demo)
                              │
                              ▼
                     View Razor + ViewModel kiểu mạnh + Partial + View Component
```

| Thư mục | Vai trò |
|---|---|
| `Controllers/` | 23 controller. Lớp cơ sở `MtaController` cung cấp thông báo PRG (`BaoThanhCong`, `BaoLoi`, `SauKhiXuLy`) và chuyển hướng nội bộ an toàn |
| `Models/Entities` | Thực thể ánh xạ 18 bảng của ERD (`Docs/CSDL.md`): tên bảng viết hoa liền (DONVI, RANGOAI, CAPPHATGIAY…), tên cột chữ thường như sơ đồ |
| `Models/Identity` | `NguoiDung : IdentityUser<int>` ánh xạ vào bảng `NGUOIDUNG` (mỗi đơn vị một tài khoản) |
| `Models/Enums` | Kiểu liệt kê và mã hệ thống (loại ra ngoài, nhóm quyền, trạng thái, mã tham số) |
| `Models/NghiepVu` | Mô hình nghiệp vụ không lưu trữ: `DangKy` (gom 3 loại đơn), `DangKyInfo` (trạng thái tính toán), `CayDonVi`, `KetQua`, quy tắc |
| `ViewModels/` | ViewModel cho từng màn hình, có DataAnnotations để kiểm tra dữ liệu đầu vào |
| `Services/Interfaces`, `Services/Implementations` | 20 dịch vụ đăng ký `Scoped` qua DI |
| `Data/` | `ApplicationDbContext`, cấu hình Fluent API, migration `KhoiTao`, bộ sinh dữ liệu giả lập, khởi tạo CSDL |
| `Authorization/` | Thuộc tính `[QuyenMoDun]`, handler, policy provider động, danh mục 15 mô đun, claims |
| `Middleware/`, `Filters/` | Tiêu đề bảo mật HTTP; bộ lọc chuyển lỗi ràng buộc CSDL thành thông báo thân thiện |
| `Validators/` | Thuộc tính kiểm tra tùy biến (`MaDinhDanh`, `ThoiDiemSau`) |
| `ViewComponents/` | `SidebarMenu` (menu theo quyền, số việc cần xử lý), `ThanhTrangThai` |
| `Helpers/`, `Extensions/` | Phân trang, CSV, định dạng thời gian, HTML helper; cấu hình DI và chế độ dữ liệu |
| `wwwroot/` | CSS/JS/logo lấy từ bản HTML gốc, thư viện jQuery Validation đặt cục bộ |

## 2. Chế độ dữ liệu

Khóa `HeThong:CheDoDuLieu`:

- **Demo** (mặc định): SQLite trong `App_Data/mta_access_demo.db`, tạo bằng `EnsureCreated`, tự nạp dữ liệu giả lập. Không cần SQL Server, không cần Internet. Kiểu cột riêng của SQL Server được bỏ khi chạy SQLite (`ApplicationDbContext.OnModelCreating`).
- **SqlServer**: dùng `ConnectionStrings:SqlServer`, áp dụng migration khi khởi động. Nếu chuỗi trống hoặc không kết nối được trong 5 giây, ứng dụng ghi cảnh báo, **tự chuyển sang Demo** và hiển thị lý do trên thanh trạng thái. Ứng dụng không dừng vì thiếu SQL Server.

Dữ liệu mẫu được sinh với thời điểm tương đối so với ngày chạy (đăng ký hôm nay, tuần này, tháng trước…), nên các màn hình luôn có dữ liệu để trình diễn.

## 3. Xác thực: ASP.NET Core Identity ↔ bảng `NGUOIDUNG`

Mỗi đơn vị (lớp, đại đội, tiểu đoàn, Học viện, vệ binh) dùng chung **một tài khoản**; không có bảng cán bộ. Phạm vi dữ liệu lấy theo `NGUOIDUNG.donvi`. Khi duyệt, người dùng ghi tên người ký vào cột ký của đơn (`ch_c`, `ch_pheduyet`, `ch_d`, `thutruong_hv`, `chihuy_d`, `thutruong_hocvien`).

| Thuộc tính Identity | Cột `NGUOIDUNG` | Ghi chú |
|---|---|---|
| `Id` | `ma_nd` | int tự tăng, là khóa ngoại ở RANGOAI, TRANHTHU, THINGOAINGU, VIPHAM, LSDANGNHAP, NHATKYHD |
| `UserName` | `tendangnhap` | Chỉ mục duy nhất |
| `PasswordHash` | `matkhau` | PBKDF2 (HMAC-SHA512, 100.000 vòng) của Identity, muối nằm trong chuỗi băm |
| `TenNd`, `CapBac`, `ChucVu`, `MaDv`, `TinhTrang` | `ten_nd`, `capbac`, `chucvu`, `donvi`, `tinhtrang` | Cột của ERD; `tinhtrang = 0` là khóa |
| `NhomQuyen` (thêm) | `ma_nhom` | FK → NHOMND |
| `NormalizedUserName` (thêm) | `tendangnhap_chuanhoa` | Chỉ mục duy nhất |
| `SecurityStamp` (thêm) | `tem_baomat` | Đổi khi đổi/đặt lại mật khẩu, đổi nhóm quyền, khóa tài khoản: phiên cũ mất hiệu lực trong ≤ 1 phút |
| `ConcurrencyStamp` (thêm) | `tem_dongbo` | Chống ghi đè đồng thời |
| `LockoutEnabled`, `LockoutEnd`, `AccessFailedCount` (thêm) | `cho_phep_khoa`, `khoa_den`, `so_lan_sai` | Sai 5 lần khóa 15 phút |
| Email, điện thoại, 2FA | (không ánh xạ) | `Ignore` trong Fluent API, hệ thống không dùng |

Bảng phụ bắt buộc của Identity store được đặt tên `NGUOIDUNG_CLAIM`, `NGUOIDUNG_DANGNHAP_NGOAI`, `NGUOIDUNG_TOKEN` (không dùng trong nghiệp vụ). Không dùng bảng vai trò của Identity: vai trò là NHOMND.

Đăng nhập dùng `CheckPasswordSignInAsync` (đếm lần sai, khóa tạm) rồi `SignInWithClaimsAsync`. Mỗi lần đăng nhập thành công ghi một dòng LSDANGNHAP; lần nhập sai ghi NHATKYHD ("Đăng nhập thất bại"). Mã dòng LSDANGNHAP được đưa vào cookie (claim `mta:ma_lsdn`) để khi đăng xuất ghi `thoigiandangxuat`. `MtaClaimsPrincipalFactory` đưa vào cookie: nhóm quyền, tên nhóm, mã và tên đơn vị, giờ đăng nhập. Cookie `MTAAccess.Auth`: HttpOnly, SameSite=Strict, Secure khi chạy HTTPS, hết hạn trượt 30 phút.

## 4. Phân quyền

1. **Chính sách mặc định** (`FallbackPolicy`): mọi action yêu cầu đăng nhập, trừ trang đăng nhập và trang lỗi (`[AllowAnonymous]`).
2. **RBAC theo mô đun**: `[QuyenMoDun(MaMoDun.M05, MucQuyen.CapNhat)]` trên controller/action. Policy provider tạo chính sách động, handler đọc ma trận `PHANQUYEN` (nhóm × mô đun → Không/Xem/Cập nhật, có bộ nhớ đệm, xóa khi lưu phân quyền). Kiểm tra **phía máy chủ** cho cả GET và POST; menu chỉ là phần hiển thị.
3. **Phạm vi dữ liệu**: `IPhamViService` xác định lớp/đại đội/tiểu đoàn người dùng quản lý. Mọi truy vấn trong service lọc theo phạm vi; bản ghi ngoài phạm vi trả về 404 (không tiết lộ sự tồn tại).
4. **Quy tắc theo cấp duyệt**: tài khoản lớp chỉ lập/gửi danh sách của lớp mình; tài khoản đại đội xét duyệt cấp 2, phát vé, xác nhận có mặt; tiểu đoàn duyệt cấp 3 và lập công văn thi ngoại ngữ; Học viện duyệt cấp 4; chỉ nhóm vệ binh được ghi lượt ra vào.

## 5. Biện pháp an toàn đã áp dụng

| Yêu cầu | Cách thực hiện |
|---|---|
| Xác thực bằng ASP.NET Core Identity | `AddIdentityCore<TaiKhoan>` + `SignInManager`, băm PBKDF2, khóa tài khoản |
| Bảo vệ Controller/Action | `FallbackPolicy` + `[QuyenMoDun]`; kiểm thử tự động gọi thẳng URL không có quyền |
| Chống CSRF | `AutoValidateAntiforgeryTokenAttribute` toàn cục, `<form method="post">` qua Tag Helper tự chèn mã; cookie `MTAAccess.Csrf` |
| Chống SQL Injection | Chỉ dùng LINQ/EF Core có tham số. Câu lệnh SQL thô duy nhất (`SET IDENTITY_INSERT` khi phục hồi) chỉ nhận tên bảng trong danh sách trắng |
| Chống XSS | Razor tự mã hóa HTML; `Html.Raw` chỉ dùng một chỗ cho khối JSON gợi ý (đã mã hóa bằng `JavaScriptEncoder.Default`, không thực thi); CSP `default-src 'self'`, không có script nội tuyến |
| Kiểm soát phiên | Cookie HttpOnly/SameSite Strict, hết hạn 30 phút, kiểm tra `SecurityStamp` mỗi phút, đăng xuất bằng POST |
| Kiểm tra dữ liệu đầu vào | DataAnnotations + thuộc tính tùy biến + kiểm tra quy tắc trong service; kiểm tra lại ở máy chủ kể cả khi đã kiểm tra phía trình duyệt |
| Nhật ký kiểm toán | `NHATKYHD` ghi tài khoản, thời điểm, máy, bảng, khóa, giá trị cũ/mới; chuỗi băm SHA-256 nối tiếp giúp phát hiện sửa ngoài chương trình (M14 → Kiểm tra toàn vẹn) |
| Không ghi mật khẩu vào nhật ký | Các thao tác tài khoản chỉ ghi tên, nhóm quyền; không ghi mật khẩu, chuỗi băm, tem bảo mật (có kiểm thử) |
| HTTPS | `HeThong:BatBuocHttps=true` bật chuyển hướng HTTPS + HSTS khi triển khai. Demo cục bộ chạy HTTP để không cần chứng chỉ |
| Không phụ thuộc CDN/Internet | Toàn bộ CSS/JS/logo đặt trong `wwwroot`; kiểm thử tự động kiểm tra không có `src`/`href` ra ngoài |
| Không hard-code bí mật | Không có mật khẩu trong mã nguồn. Mật khẩu mẫu đọc từ cấu hình (`appsettings.Development.json` cho demo), chuỗi kết nối dùng Windows Authentication hoặc biến môi trường/user-secrets |
| Thông báo lỗi | Trang `/Loi/{ma}` không hiển thị chi tiết ngoại lệ; lỗi ghi vào log máy chủ |
| Tiêu đề HTTP | `X-Content-Type-Options`, `X-Frame-Options: DENY`, `Referrer-Policy`, `Permissions-Policy`, CSP, `Cache-Control: no-store` cho trang HTML |

Hệ thống là sản phẩm học tập, **chưa được đánh giá chính thức** theo bất kỳ tiêu chuẩn an toàn thông tin quân sự nào.

## 6. Giao diện

- `_Layout` (khung chính), `_LoginLayout` (đăng nhập), `_PrintLayout` (bản in), partial `_Header`, `_Footer`, `_Notification`, `_Pagination`, `_Tabs`, `_ValidationScriptsPartial`, `_ThongBaoKetQua`.
- View Component `SidebarMenu` dựng menu theo nhóm (Nghiệp vụ ra vào, Tổng hợp, Dữ liệu nền, Quản trị hệ thống), chỉ hiện mô đun được cấp quyền, kèm số việc cần xử lý; không có biểu tượng, không có mã chức năng.
- Không có thư mục `wwwroot/fonts`: Segoe UI là phông hệ thống của Windows (không được phép đóng gói lại), CSS dùng chuỗi dự phòng `'Segoe UI', Tahoma, Arial, sans-serif` nên chạy ngoại tuyến vẫn hiển thị đúng tiếng Việt.
- Giữ logo MTA, tông xanh lá, phông Segoe UI, bố cục sidebar/header/dashboard của bản HTML gốc (`Docs/GiaoDienGoc/MTAAccess.html`).
- Mẫu PRG (Post/Redirect/Get) với `TempData` để thông báo kết quả; xác nhận thao tác nguy hiểm bằng `data-confirm` (JS cục bộ).

## 7. Sao lưu, phục hồi (M15)

Sao lưu dữ liệu nghiệp vụ ra tệp JSON `App_Data/SaoLuu/saoluu_{so}_{thoi_gian}.json` có mã băm SHA-256 (dùng được ở cả hai chế độ). Phục hồi chạy trong giao dịch, tự sao lưu dữ liệu hiện tại trước khi phục hồi, giữ nguyên chuỗi băm nhật ký. Ở SQL Server có thể dùng thêm `Database/Scripts/03_sao_luu_sql_server.sql` (BACKUP DATABASE).
