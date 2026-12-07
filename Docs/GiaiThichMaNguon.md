# Giải thích mã nguồn MTA Access

Tài liệu này giúp đọc hiểu và trình bày dự án: mỗi thành phần làm gì, thành phần nào gọi thành phần nào, và một yêu cầu đi qua hệ thống như thế nào. Nên đọc theo thứ tự: mục 1 (bức tranh chung) → mục 2 (khởi động) → mục 3–8 (từng tầng) → mục 9 (các luồng nghiệp vụ).

---

## 1. Bức tranh chung

### 1.1. Solution gồm gì

```
MTAAccess.sln
├── global.json            Ghim .NET SDK 8.0 để Visual Studio / dotnet CLI build đúng phiên bản
├── MTAAccess.Web/         Ứng dụng web (toàn bộ chương trình)
├── MTAAccess.Tests/       110 kiểm thử tự động, tham chiếu tới MTAAccess.Web
├── Database/              Script SQL Server: tạo CSDL, tạo bảng, dữ liệu mẫu, sao lưu, truy vấn kiểm tra
├── Docs/                  Tài liệu (CSDL phiên bản 2, kiến trúc, đối chiếu mã với CSDL, ánh xạ mô đun, báo cáo kiểm thử, giao diện gốc)
└── .vscode/               Cấu hình chạy F5, tác vụ build/test trong VS Code
```

### 1.2. Kiến trúc phân tầng

Dự án theo mô hình **MVC + tầng dịch vụ (Service Layer)**. Mỗi tầng chỉ gọi tầng ngay dưới nó:

```
 Trình duyệt
     │  HTTP request (GET xem trang / POST gửi form)
     ▼
┌──────────────────────────────────────────────────────────────┐
│ Pipeline (Program.cs): Middleware bảo mật → Routing →        │
│ Authentication (cookie) → Authorization ([QuyenMoDun])       │
└──────────────────────────────────────────────────────────────┘
     ▼
┌──────────────────────────────────────────────────────────────┐
│ CONTROLLER (Controllers/)  – "người điều phối", rất mỏng     │
│  nhận ViewModel → kiểm tra ModelState → gọi Service          │
│  → chọn View hoặc Redirect                                    │
└──────────────────────────────────────────────────────────────┘
     ▼  gọi qua interface (I...Service)
┌──────────────────────────────────────────────────────────────┐
│ SERVICE (Services/)  – "bộ não nghiệp vụ"                    │
│  quy tắc, phạm vi dữ liệu, tính trạng thái, ghi nhật ký      │
└──────────────────────────────────────────────────────────────┘
     ▼
┌──────────────────────────────────────────────────────────────┐
│ DATA (Data/ApplicationDbContext + Models/Entities)           │
│  EF Core dịch LINQ → SQL có tham số                          │
└──────────────────────────────────────────────────────────────┘
     ▼
 SQL Server  hoặc  SQLite (chế độ Demo)

 Chiều trả về: Service trả ViewModel / KetQua → Controller → View Razor
 (Views/) dựng HTML, dùng Layout + Partial + View Component.
```

Vì sao tách như vậy:

- **Controller mỏng**: chỉ nhận dữ liệu và chuyển tiếp, nên dễ đọc, dễ kiểm thử.
- **Service** gom toàn bộ quy tắc nghiệp vụ một chỗ. Nhiều controller dùng chung một service, ví dụ `XetDuyetController` và `PheDuyetController` cùng dùng `IXetDuyetService`.
- **Interface** (`Services/Interfaces`) cho phép thay phần cài đặt mà không sửa controller. Tất cả được nối với nhau bằng **Dependency Injection** (DI), xem mục 2.2.

---

## 2. Khởi động ứng dụng

### 2.1. `Program.cs`: điểm bắt đầu

Thứ tự chạy:

1. `WebApplication.CreateBuilder(args)` đọc cấu hình: `appsettings.json`, rồi `appsettings.{Môi trường}.json`, rồi biến môi trường, rồi tham số dòng lệnh. Nguồn đọc sau ghi đè nguồn đọc trước.
2. Đăng ký dịch vụ vào DI, qua ba hàm mở rộng trong `Extensions/ServiceCollectionExtensions.cs`:
   - `AddMtaDuLieu`: chọn chế độ dữ liệu, đăng ký `ApplicationDbContext`.
   - `AddMtaXacThuc`: cấu hình Identity, cookie, phân quyền, chống giả mạo.
   - `AddMtaNghiepVu`: đăng ký MVC, bộ lọc toàn cục và 20 service.
3. Nếu chạy với `--xuat-sql-du-lieu-mau <tệp>`: xuất dữ liệu mẫu ra script SQL rồi thoát (công cụ sinh `Database/SeedData/02_du_lieu_mau.sql`).
4. `KhoiTaoCsdl.ChayAsync` (`Data/KhoiTaoCsdl.cs`) tạo CSDL nếu chưa có (Demo dùng `EnsureCreated`, SQL Server dùng `Migrate`). Nếu chưa có đơn vị nào thì gọi `DuLieuMauSeeder` nạp dữ liệu giả lập.
5. Dựng **pipeline** middleware (thứ tự rất quan trọng):

```
UseExceptionHandler("/Loi/500")      bắt lỗi chưa xử lý → trang lỗi thân thiện (môi trường không phải Development)
UseHsts + UseHttpsRedirection        chỉ khi HeThong:BatBuocHttps = true
UseForwardedHeaders                  nhận biết HTTPS khi chạy sau reverse proxy
TieuDeBaoMatMiddleware               thêm tiêu đề bảo mật HTTP (CSP, X-Frame-Options...)
UseStatusCodePagesWithReExecute      mã 404/403/400 → hiển thị /Loi/{mã}
UseStaticFiles                       phục vụ wwwroot (css, js, ảnh), không cần đăng nhập
UseRouting                           xác định controller/action từ URL
UseAuthentication                    đọc cookie MTAAccess.Auth → User (ClaimsPrincipal)
UseAuthorization                     kiểm tra [QuyenMoDun] / FallbackPolicy
MapControllerRoute                   "{controller=Dashboard}/{action=Index}/{id?}"
```

Ví dụ: URL `/DangKy/ChiTiet/15` được định tuyến tới `DangKyController.ChiTiet(id: 15)`.

6. Dòng cuối `public partial class Program;` để dự án kiểm thử khởi chạy được ứng dụng (`WebApplicationFactory<Program>`).

### 2.2. Dependency Injection: ai được "tiêm" vào ai

Ví dụ `XetDuyetController` khai báo trong constructor:

```csharp
public XetDuyetController(IXetDuyetService xetDuyet) { _xetDuyet = xetDuyet; }
```

ASP.NET Core thấy cần `IXetDuyetService` nên tạo `XetDuyetService`. Đến lượt nó, `XetDuyetService` lại cần `ApplicationDbContext`, `INguoiDungHienTai`, `IDangKyTruyVanService`, `IQuyTacService`, `INhatKyService`… và DI tự tạo đủ chuỗi đó. Các service đăng ký dạng **Scoped**: mỗi request HTTP có một bộ riêng, dùng chung một `DbContext`. Nhờ vậy dữ liệu nghiệp vụ và dòng nhật ký được lưu trong cùng một lần `SaveChanges`.

### 2.3. Chế độ dữ liệu (`AddMtaDuLieu`)

```
HeThong:CheDoDuLieu = "SqlServer"?
   ├─ có chuỗi kết nối và kết nối thử được (≤ 5 giây) → UseSqlServer, áp dụng migration
   └─ không → ghi cảnh báo, chuyển sang Demo
HeThong:CheDoDuLieu = "Demo" (mặc định)
   └─ UseSqlite("App_Data/mta_access_demo.db"), EnsureCreated
```

Kết quả được lưu vào singleton `TrangThaiDuLieu` và hiển thị ở thanh trạng thái cuối trang (`ThanhTrangThaiViewComponent`). Nhờ cơ chế này, ứng dụng **không bao giờ dừng vì thiếu SQL Server**.

### 2.4. Tệp cấu hình

| Tệp | Nội dung |
|---|---|
| `appsettings.json` | Cấu hình chung: chế độ Demo, chuỗi SQLite, thư mục sao lưu, `MatKhauMau` để **trống** (không đưa mật khẩu vào cấu hình chung) |
| `appsettings.Development.json` | Chỉ dùng khi chạy thử: chuỗi LocalDB (Windows Authentication, không có mật khẩu), `MatKhauMau = 123456` |
| `Properties/launchSettings.json` | Các profile F5: *Demo (http)*, *Demo (https)*, *SQL Server (LocalDB)* |
| `Extensions/CauHinhHeThong.cs` | Lớp C# ánh xạ mục `HeThong` của cấu hình |

---

## 3. Tầng dữ liệu (`Models/` và `Data/`)

### 3.1. Thực thể (`Models/Entities`)

Mỗi lớp C# tương ứng một bảng của ERD 18 bảng ([CSDL.md](CSDL.md), sơ đồ [SoDo/ERD.png](SoDo/ERD.png)). Bảng đối chiếu đầy đủ lớp ↔ bảng ở [DoiChieuThietKe.md](DoiChieuThietKe.md). Các thực thể được gom theo nhóm:

| Tệp | Lớp → bảng |
|---|---|
| `DonVi.cs` | `DonVi` → DONVI (cây đơn vị, `MaDvCha` → `donvi_captren`) |
| `DanhMuc.cs` | `CapBac` → CAPBAC, `ChucVu` → CHUCVU; `KhungGio` (không phải bảng, đọc từ cấu hình `QuyDinh`), `GoiYViPham` (5 tên vi phạm gợi ý) |
| `NhanSu.cs` | `HocVien` → HOCVIEN (`HoTen` → `ten_hv`, `MaLop` → `ma_donvi`) |
| `NghiepVu.cs` | `RaNgoai` → RANGOAI, `TranhThu` → TRANHTHU, `ThiNgoaiNgu` → THINGOAINGU, `CtThiNgoaiNgu` → CT_THINGOAINGU, `GiayRaVao` → GIAYRAVAO, `CapPhatGiay` → CAPPHATGIAY, `LuotRaVao` → LUOTRAVAO, `ViPham` → VIPHAM |
| `HeThong.cs` | `NhomQuyen` → NHOMND, `Quyen` → QUYEN, `PhanQuyen` → PHANQUYEN, `NhatKy` → NHATKYHD, `LichSuDangNhap` → LSDANGNHAP |
| `LoaiRaNgoai.cs` | Danh mục cố định 5 loại ra ngoài (không phải bảng): tên, loại đơn, cấp duyệt cuối, giới hạn lần/tháng |
| `Models/Identity/NguoiDung.cs` | `NguoiDung : IdentityUser<int>` → NGUOIDUNG (mỗi đơn vị một tài khoản) |
| `Models/NghiepVu/DangKy.cs` | Lớp miền (không phải bảng) gom 3 loại đơn RANGOAI, TRANHTHU, CT_THINGOAINGU để các màn hình dùng chung; mã đơn `R…`, `T…`, `N…` |

Thuộc tính dạng `ICollection<...>` hoặc đối tượng (ví dụ `RaNgoai.HocVien`, `ThiNgoaiNgu.ChiTiets`) là **navigation property**: EF Core dùng chúng để nối bảng (`JOIN`) khi gọi `.Include(...)`.

Quan hệ chính của luồng nghiệp vụ:

```
HOCVIEN ─< RANGOAI ─┐
HOCVIEN ─< TRANHTHU ┴─< CAPPHATGIAY >─ GIAYRAVAO (vé của đại đội, dùng lại)
                              └─< LUOTRAVAO (1 ra, 2 vào cổng, 3 có mặt ở đại đội) ─< VIPHAM
THINGOAINGU (công văn) ─< CT_THINGOAINGU >─ HOCVIEN
                              └─< LUOTRAVAO (ra cổng bằng công văn, không vé)
  ( A ─< B : một A có nhiều B )
```

Người ký từng cấp nằm ở cột ký của đơn (`ch_c`, `ch_pheduyet`, `ch_d`, `thutruong_hv`, `chihuy_d`, `thutruong_hocvien`); thời điểm duyệt và lý do không duyệt đọc từ NHATKYHD.

### 3.2. Kiểu liệt kê và mô hình nghiệp vụ

- `Models/Enums/CacKieuLietKe.cs`: các giá trị mã hóa, ví dụ `CapDonVi` (1 lớp … 4 Học viện, 5 cơ quan), `LoaiDon`, `NoiPhatHien`, `TrangThaiTichKe`, `KetQuaDuyet` (0 từ chối, 1 đồng ý), `HuongRaVao` (1 ra, 2 vào), `TrangThaiGiay`, `MucQuyen` (Không/Xem/Cập nhật).
- `Models/Enums/MaHeThong.cs`: mã cố định như loại ra ngoài (`NGAY_NGHI`, `GIO_NGHI`, `TT_BAC`, `TT_NAM`…), mã lỗi vi phạm, mã tham số.
- `Models/NghiepVu/`: các lớp **không lưu vào CSDL**, chỉ dùng để tính toán:
  - `DangKyInfo`: một đăng ký kèm mọi thứ liên quan và **trạng thái đã tính** (xem mục 4.3).
  - `CayDonVi`: cây tổ chức trong bộ nhớ, trả lời các câu hỏi như "lớp này thuộc đại đội nào".
  - `KetQua` / `KetQua<T>`: kết quả service trả về cho controller, gồm `ThanhCong`, `ThongBao`, `Loi`, `CanhBao`, `CanXacNhan`.
  - `QuyTac.cs`: `KiemTraDangKy` (lỗi + cảnh báo), `DeXuat` (Đề nghị duyệt / Cân nhắc / Không đề nghị, kèm căn cứ), `ChiTieuVe` (chỉ tiêu vé của lớp trong một ngày), `DinhMucVe` (định mức và tình trạng tủ vé của đại đội).

### 3.3. `Data/ApplicationDbContext.cs`

- Kế thừa `IdentityUserContext<NguoiDung, int>` nên có sẵn các bảng Identity (khóa `ma_nd` kiểu int). Khai báo `DbSet<...>` cho từng bảng.
- `OnModelCreating` nạp mọi cấu hình trong `Data/Configurations/*.cs` (Fluent API: tên bảng, tên cột snake_case, kiểu, khóa, CHECK, chỉ mục). Khi chạy SQLite, hàm này bỏ kiểu cột riêng của SQL Server và lưu cột decimal dạng số thực để ràng buộc CHECK so sánh đúng.
- **Ghi đè `SaveChangesAsync`**: trước khi lưu, nếu có dòng NHATKYHD mới thì tính `ma_kiemtra = SHA-256(mã băm dòng trước | nội dung dòng này)`. Đây là "chuỗi băm": sửa một dòng cũ ngoài chương trình sẽ làm sai mã băm của mọi dòng sau nó. Một khóa (`SemaphoreSlim`) bảo đảm hai request không tính chuỗi cùng lúc.

### 3.4. Các tệp khác trong `Data/`

| Tệp | Tác dụng |
|---|---|
| `Configurations/*.cs` | Fluent API theo nhóm: `ToChucConfiguration.cs` (DONVI, CAPBAC, CHUCVU, HOCVIEN), `HeThongConfiguration.cs` (NGUOIDUNG và 3 bảng phụ Identity, NHOMND, QUYEN, PHANQUYEN, LSDANGNHAP, NHATKYHD), `NghiepVuConfiguration.cs` (RANGOAI, TRANHTHU, THINGOAINGU, CT_THINGOAINGU, GIAYRAVAO, CAPPHATGIAY, LUOTRAVAO, VIPHAM). Mọi cột đặt tên tường minh theo ERD |
| `Migrations/*_KhoiTao.cs` | Migration EF Core sinh tự động: mã C# tạo toàn bộ bảng trên SQL Server |
| `Seed/DuLieuMauSeeder.cs` | Sinh dữ liệu giả lập (4 tiểu đoàn, 15 đại đội, 49 lớp, khoảng 1.300 học viên, 71 tài khoản đơn vị, quyền, tủ vé đúng định mức, đơn, công văn, phát vé, lượt ra vào, có mặt, vi phạm và nhật ký duyệt) với thời gian tính theo ngày chạy. Danh mục quyền ở `DanhSachQuyen()`, phân quyền mặc định ở `PhanQuyenMacDinh()` |
| `Seed/XuatSqlDuLieuMau.cs` | Chuyển dữ liệu mẫu thành câu lệnh `INSERT` cho SQL Server |
| `KhoiTaoCsdl.cs` | Tạo/migrate CSDL và gọi seeder khi khởi động |
| `ThietKeDbContextFactory.cs` | Chỉ dùng khi chạy lệnh `dotnet ef`: tạo DbContext SQL Server để sinh migration |

---

## 4. Tầng dịch vụ (`Services/`)

### 4.1. Bảng service

| Interface → lớp cài đặt | Phụ trách | Dùng bởi |
|---|---|---|
| `INguoiDungHienTai` → `NguoiDungHienTai` | Đọc thông tin tài khoản đăng nhập từ cookie (claims): `ma_nd`, tên đăng nhập, nhóm quyền, đơn vị, mã dòng lịch sử đăng nhập, cấp duyệt, máy truy cập | Gần như mọi service |
| `IPhamViService` → `PhamViService` | Dựng `CayDonVi` (có bộ nhớ đệm) và trả về các lớp/đại đội người dùng được quản lý | Mọi service có truy vấn dữ liệu |
| `IPhanQuyenService` → `PhanQuyenService` | Tra PHANQUYEN, gộp quyền "Mxx"/"MxxC" thành mức xem/cập nhật (có bộ nhớ đệm 10 phút, xóa khi lưu phân quyền) | `QuyenMoDunHandler`, `SidebarMenu`, M01 |
| `IDangKyTruyVanService` → `DangKyTruyVanService` | Đọc 3 bảng đơn (RANGOAI, TRANHTHU, CT_THINGOAINGU) kèm lần cấp vé gần nhất và lượt ra vào, gom thành `DangKy` rồi gọi `TrangThaiDangKyCalculator`. `TrongPhamViAsync` tự lọc theo phạm vi | Hầu hết service nghiệp vụ |
| `IQuyTacService` → `QuyTacService` | Quy tắc: năm học (lên năm tháng 8), tỷ lệ vé, định mức tủ vé đại đội, chỉ tiêu vé của lớp theo ngày, khung giờ (cấu hình `QuyDinh`), trùng thời gian, số lần/tháng, miền tranh thủ theo tỉnh của địa chỉ, vi phạm gần đây; đề xuất duyệt | M04, M05, M13 |
| `INhatKyService` → `NhatKyService` | `Ghi` (thêm dòng nhật ký, lưu cùng dữ liệu), `GhiNgayAsync` (ghi và lưu ngay), danh sách, kiểm tra toàn vẹn | Mọi thao tác ghi |
| `IDangKyService` | M04: thêm/sửa/xóa đơn nháp, gửi tất cả đơn nháp của lớp, chi tiết (dòng thời gian đọc từ NHATKYHD) | `DanhSachDeNghiController`, `DangKyController` |
| `IXetDuyetService` | M05, M07: danh sách chờ, ra quyết định, bản in | `XetDuyetController`, `PheDuyetController` |
| `ITongHopService` | M06: tổng hợp cho tiểu đoàn, lập và in công văn thi ngoại ngữ | `TongHopController` |
| `IGiayToService` | M08: phát vé, xác nhận có mặt (thu vé, tự ghi về muộn), thu vé khi không ra, báo mất, tìm thấy, tủ vé, bổ sung vé theo định mức, in giấy tranh thủ | `CapGiayController`, `GiayRaVaoController` |
| `IRaVaoService` | M09: tra số vé / số giấy tranh thủ / mã học viên, kiểm tra hiệu lực và đúng ngày, ghi lượt, cập nhật tích kê, lập vi phạm khi không đạt yêu cầu | `LuotRaVaoController` |
| `ILichSuService` | M10: lịch sử, tra cứu, hồ sơ, CSV | `LichSuController` |
| `IViPhamService` | M11: vi phạm, sai lệch, xử lý | `ViPhamController` |
| `IBaoCaoService` | M12: thống kê, in, CSV | `BaoCaoController` |
| `IDieuHanhService` | M13: đối chiếu kế hoạch/thực tế, cảnh báo, tham số | `DieuHanhController` |
| `IDanhMucService` | M02: đơn vị, khung giờ, tỷ lệ vé, lỗi vi phạm, cấp bậc, chức vụ | `DonViController`, `DanhMucController` |
| `INhanSuService` | M03: học viên | `HocVienController` |
| `ITinhThanhService` | Danh sách tỉnh từ API (`HeThong:ApiTinhThanh`), có danh sách 34 tỉnh, thành dự phòng khi không có mạng | `NhanSuService`, dữ liệu mẫu |
| `ITaiKhoanService` | Đăng nhập/xuất (ghi LSDANGNHAP), đổi mật khẩu, M01 tài khoản và phân quyền | `AccountController`, `TaiKhoanController`, `PhanQuyenController` |
| `ISaoLuuService` | M15: sao lưu/phục hồi | `SaoLuuController`, `TaiKhoanService` (tự sao lưu khi đăng nhập) |
| `IDashboardService` | Số liệu trang làm việc, số việc trên menu | `DashboardController`, `SidebarMenu` |

### 4.2. Phạm vi dữ liệu

`PhamViService` biết người dùng thuộc đơn vị nào (claim `MaDonVi`) và trả về danh sách lớp người đó quản lý:

```
Tài khoản lớp       → chỉ lớp của mình
Tài khoản đại đội   → các lớp trong đại đội
Tiểu đoàn           → các lớp trong tiểu đoàn
Văn phòng, quản trị → toàn Học viện
```

Mọi truy vấn trong service đều thêm điều kiện `MaLop thuộc danh sách đó`. Bản ghi ngoài phạm vi coi như không tồn tại, controller trả **404**. Như vậy kể cả khi người dùng sửa mã số trên URL cũng không xem được dữ liệu của đơn vị khác.

### 4.3. Trạng thái đăng ký: tính, không lưu

Các bảng đơn chỉ lưu `trangthai_duyet` (nháp, chờ từng cấp, đã duyệt, không duyệt). Phần sau khi duyệt được `TrangThaiDangKyCalculator.Tinh(dk, now)` suy ra từ CAPPHATGIAY và LUOTRAVAO:

```
trangthai_duyet = 0                              → Nháp
trangthai_duyet = 5                              → Không duyệt
trangthai_duyet = 1, 2, 3                        → Chờ Đại đội / Tiểu đoàn / Học viện
Chưa phát vé (ra ngoài, tranh thủ)?              → Đã duyệt, chưa phát vé
Chưa có lượt ra?   quá giờ về hoặc đã thu vé     → Không ra
                   còn hạn                       → Đã phát vé, chưa ra cổng
Có ra, chưa vào?   quá giờ về                    → Quá giờ, chưa vào
                   còn hạn                       → Đang ở ngoài
Đã vào cổng?       có lượt huongdi = 3           → Hoàn thành
                   chưa xác nhận                 → Đã vào cổng, chưa có mặt ở đại đội
```

Thi ngoại ngữ không có bước phát vé: duyệt đủ cấp là có thể ra cổng bằng công văn.

Lợi ích: trạng thái luôn khớp dữ liệu thật, không bao giờ "lệch" vì quên cập nhật một cột.

---

## 5. Xác thực và phân quyền (`Authorization/`, Identity)

### 5.1. Thành phần

| Tệp | Tác dụng |
|---|---|
| `Models/Identity/NguoiDung.cs` | Người dùng Identity (khóa int); thêm `TenNd`, `CapBac`, `ChucVu`, `MaDv`, `TinhTrang`, `NhomQuyen`, hàm `DangBiKhoa` |
| `Data/Configurations/HeThongConfiguration.cs` | Ánh xạ `Id → ma_nd`, `UserName → tendangnhap`, `PasswordHash → matkhau`, `LockoutEnd → khoa_den`, `MaDv → donvi`, `NhomQuyen → ma_nhom`… |
| `Authorization/MtaClaimsPrincipalFactory.cs` | Khi đăng nhập thành công: đưa nhóm quyền, tên nhóm, mã và tên đơn vị, thời điểm đăng nhập vào cookie (claims); `TaiKhoanService` thêm mã dòng LSDANGNHAP |
| `Authorization/MtaClaims.cs` | Tên các claim |
| `Authorization/QuyenMoDun.cs` | `QuyenMoDunAttribute` (gắn lên controller/action), `QuyenMoDunPolicyProvider` (tạo chính sách động `MODUN:M05:2`), `QuyenMoDunHandler` (kiểm tra trong PHANQUYEN) |
| `Authorization/DanhMucMoDun.cs` | Danh sách 15 mô đun: mã, nhóm, tên menu, tiêu đề, controller. Menu và tiêu đề trang đều lấy từ đây |

### 5.2. Kiểm tra quyền diễn ra thế nào

```
Request GET /XetDuyet  (cookie MTAAccess.Auth)
  │
  ├─ UseAuthentication: giải mã cookie → User có claim nhom_quyen = 3
  │
  ├─ UseAuthorization: action có [QuyenMoDun(M05)] → chính sách "MODUN:M05:1"
  │     └─ QuyenMoDunHandler → PhanQuyenService.MucQuyenAsync(3, "M05")
  │            ├─ ≥ Xem  → cho qua
  │            └─ thiếu  → 302 /Account/AccessDenied
  │
  ├─ Không có [QuyenMoDun] và không có [AllowAnonymous] → FallbackPolicy: chỉ cần đã đăng nhập
  └─ Chưa đăng nhập → 302 /Account/Login?ReturnUrl=...
```

Action ghi dữ liệu dùng mức `CapNhat`, ví dụ `[QuyenMoDun(MaMoDun.M05, MucQuyen.CapNhat)]` trên `QuyetDinh`. Nhóm chỉ có quyền Xem mở được trang nhưng gửi form sẽ bị từ chối. Menu ẩn mục không có quyền chỉ là phần hiển thị; lớp bảo vệ thật là bước kiểm tra trên **máy chủ**.

Ngoài quyền theo mô đun, service còn kiểm tra **thẩm quyền theo cấp**, ví dụ `XetDuyetService.QuyetDinhAsync` yêu cầu `_user.CapDuyet == capYeuCau`.

---

## 6. Controller (`Controllers/`)

### 6.1. Lớp cơ sở `MtaController`

Mọi controller nghiệp vụ kế thừa lớp này để dùng chung:

- `BaoThanhCong / BaoLoi / BaoCanhBao(text)`: đặt thông báo vào `TempData` (dùng helper `Helpers/ThongBao.cs`). Sau khi chuyển trang, partial `_Notification` hiển thị thông báo một lần.
- `SauKhiXuLy(KetQua kq, IActionResult tiepTheo)`: nếu thành công thì báo xanh, nếu lỗi thì báo đỏ, sau đó chuyển hướng. Đây là mẫu **PRG (Post → Redirect → Get)**: nhấn F5 sau khi gửi form không gửi lại lần nữa.
- `ThemLoi(KetQua)`: đưa lỗi nghiệp vụ vào `ModelState` để hiển thị trên form.
- `VeTrang(returnUrl, ...)`: chỉ chuyển tới địa chỉ **nội bộ** (`Url.IsLocalUrl`), chống chuyển hướng ra trang lạ.

### 6.2. Khuôn mẫu một action

```csharp
[HttpPost]
[ValidateAntiForgeryToken]                      // chống CSRF
[QuyenMoDun(MaMoDun.M04, MucQuyen.CapNhat)]     // phân quyền
public async Task<IActionResult> Luu(DangKyFormViewModel vm)   // model binding: form → ViewModel
{
    if (ModelState.IsValid)                     // kiểm tra DataAnnotations
    {
        var kq = await _dangKy.LuuAsync(vm);    // nghiệp vụ ở service
        if (kq.ThanhCong) { BaoThanhCong(kq.ThongBao); return RedirectToAction(...); }
        ThemLoi(kq);
    }
    await _dangKy.NapLuaChonAsync(vm);          // nạp lại danh sách chọn
    return View("Form", vm);                    // hiện lại form kèm lỗi
}
```

### 6.3. Controller đặc biệt

- `AccountController`: `[AllowAnonymous]` cho đăng nhập; đăng xuất bắt buộc POST.
- `LoiController` (`/Loi/{ma}`): trang lỗi chung, không hiển thị chi tiết ngoại lệ, chỉ ghi log máy chủ.
- `DashboardController`: trang chủ sau đăng nhập.

Bảng đầy đủ controller ↔ service ↔ view ↔ bảng xem `Docs/AnhXaMoDun.md`.

---

## 7. Giao diện (`Views/`, `ViewComponents/`, `wwwroot/`)

### 7.1. Cách một trang được ghép lại

```
_ViewStart.cshtml       → mặc định Layout = "_Layout"
_ViewImports.cshtml     → using namespace + bật Tag Helper cho mọi view

_Layout.cshtml (khung trang)
├── <aside> SidebarMenu (View Component)    menu theo quyền + số việc cần xử lý
├── _Header (partial)                       tiêu đề mô đun, ô tra cứu nhanh, tên người dùng, đổi mật khẩu, đăng xuất
├── section "ThaoTac"                       nút thao tác riêng của từng trang (nếu có)
├── _Notification (partial)                 thông báo TempData
├── @RenderBody()                           ← nội dung view của action, ví dụ XetDuyet/Index.cshtml
├── _Footer (partial) → ThanhTrangThai (VC) chế độ dữ liệu, người dùng, thời gian đăng nhập
└── section "Scripts"                       ví dụ _ValidationScriptsPartial cho trang có form
```

Các layout khác: `_LoginLayout` (trang đăng nhập, có thông báo hệ thống thử nghiệm với dữ liệu giả lập) và `_PrintLayout` (bản in, nạp `print.css` và `print.js` để tự mở hộp thoại in).

### 7.2. Partial và View Component dùng chung

| Thành phần | Tác dụng |
|---|---|
| `_Tabs` | Thanh tab của các mô đun (nhận `TabInfo`) |
| `_Pagination` | Thanh phân trang (nhận `PhanTrangInfo`, giữ nguyên bộ lọc khi chuyển trang) |
| `_ThongBaoKetQua` | Tóm tắt lỗi kiểm tra dữ liệu của form |
| `_DeXuat` | Ô hiển thị đề xuất của hệ thống (M05) |
| `XacNhanQuyetDinh` | Màn hình xác nhận khi duyệt trái đề xuất |
| `_ValidationScriptsPartial` | jQuery Validation đặt cục bộ trong `wwwroot/lib` (không dùng CDN) |
| `SidebarMenuViewComponent` | Lấy `DanhMucMoDun`, lọc theo `IPhanQuyenService`, đếm việc bằng `IDashboardService` |
| `ThanhTrangThaiViewComponent` | Đọc `TrangThaiDuLieu` và `INguoiDungHienTai` |

**Partial** chỉ hiển thị dữ liệu được truyền vào. **View Component** tự có logic và tự gọi service, nên dùng cho menu và thanh trạng thái vốn có ở mọi trang.

### 7.3. ViewModel và Tag Helper

- Mỗi view khai báo `@model TênViewModel` (ViewModel kiểu mạnh). Các ViewModel nằm trong `ViewModels/`, ví dụ `DangKyFormViewModel` có `[Required]`, `[StringLength]`, `[ThoiDiemSau(nameof(TgDi))]`.
- Tag Helper như `<input asp-for="TgDi">` tự sinh `name`, `id`, giá trị và thuộc tính kiểm tra phía trình duyệt. `<form method="post" asp-action="Luu">` tự chèn **mã chống giả mạo** (anti-forgery token).
- `Helpers/MtaHtml.cs`: hàm HTML dùng lại, ví dụ `Html.HocVien(hv)` (tên học viên kèm liên kết hồ sơ) và `Html.TrangThai(info)` (nhãn trạng thái có màu).

### 7.4. `wwwroot/`

| Tệp | Tác dụng |
|---|---|
| `css/site.css` | CSS chuyển từ bản HTML gốc (tông xanh lá, Segoe UI, bố cục sidebar/header) cộng thêm phần cho toast, phân trang, lỗi form |
| `css/print.css`, `js/print.js` | Bản in |
| `js/site.js` | Hành vi chung khai báo bằng thuộc tính `data-*`: `data-confirm` (hỏi trước khi gửi), `data-check-all` (chọn tất cả), `data-auto-submit` (đổi bộ lọc là gửi), tự ẩn thông báo, gợi ý dữ liệu khi đăng ký |
| `images/logo-mta.webp` | Logo |
| `lib/` | jQuery, jQuery Validation (cục bộ) |

Không có đoạn script viết thẳng trong trang. Vì vậy chính sách CSP `script-src 'self'` chặn được mọi script lạ bị chèn vào.

---

## 8. Thành phần hỗ trợ

| Thư mục / tệp | Tác dụng |
|---|---|
| `Middleware/TieuDeBaoMatMiddleware.cs` | Thêm vào mọi phản hồi: `Content-Security-Policy`, `X-Frame-Options: DENY` (chống nhúng iframe), `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Permissions-Policy`. Trang HTML có thêm `Cache-Control: no-store` để không lưu đệm dữ liệu nhạy cảm |
| `Filters/GhiLoiNghiepVuFilter.cs` | Bộ lọc toàn cục. Khi CSDL từ chối thao tác (ví dụ xóa đơn vị còn học viên → `DbUpdateException`), bộ lọc đổi lỗi đó thành thông báo dễ hiểu thay vì trang lỗi 500 |
| `Validators/MaDinhDanhAttribute.cs` | Kiểm tra định dạng mã (chữ, số, dấu chấm, gạch) |
| `Validators/ThoiDiemSauAttribute.cs` | Kiểm tra thời điểm này phải sau thời điểm kia (giờ về sau giờ đi) |
| `Helpers/TrangDuLieu.cs` | Phân trang một danh sách |
| `Helpers/TepCsv.cs` | Tạo CSV UTF-8 có BOM (Excel đọc đúng tiếng Việt), chặn chèn công thức `=`, `+`, `-`, `@` |
| `Helpers/ThoiGian.cs`, `HienThi.cs` | Định dạng ngày giờ, thời lượng; tên và màu hiển thị của các trạng thái |
| `Helpers/ThongBao.cs`, `TabInfo.cs` | Thông báo qua TempData, dữ liệu thanh tab |
| `Helpers/BoQuaDieuHuong.cs` | Khi chuyển thực thể thành JSON (nhật ký, sao lưu): chỉ lấy cột dữ liệu, bỏ thuộc tính điều hướng và các trường nhạy cảm (`PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`) |
| `GlobalUsings.cs` | Khai báo `using` dùng chung cho cả dự án |

---

## 9. Các luồng hoạt động

### 9.1. Đăng nhập

```
[Trình duyệt] GET /Account/Login
   └─ AccountController.Login (GET, AllowAnonymous) → View Login (+ anti-forgery token)

[Trình duyệt] POST /Account/Login (TenDangNhap, MatKhau, token)
   ├─ Kiểm tra token CSRF (sai → 400)
   ├─ ModelState (thiếu trường → hiện lại form)
   └─ TaiKhoanService.DangNhapAsync
        ├─ UserManager.FindByNameAsync → không có → "Tên đăng nhập hoặc mật khẩu không đúng."
        ├─ Đang bị khóa? → báo khóa đến giờ nào
        ├─ SignInManager.PasswordSignInAsync(lockoutOnFailure: true)
        │     ├─ so khớp băm PBKDF2 trong mat_khau_bam
        │     ├─ sai → so_lan_sai + 1; đủ 5 lần → khoa_den = now + 15 phút
        │     └─ đúng → MtaClaimsPrincipalFactory tạo claims → ghi cookie MTAAccess.Auth
        ├─ NhatKyService: "Đăng nhập" / "Đăng nhập thất bại" (không ghi mật khẩu)
        └─ SaoLuuService.TuDongSaoLuuNeuCanAsync (nếu bật tự động sao lưu)
   └─ Chuyển về ReturnUrl nội bộ hoặc Dashboard
```

Phiên đăng nhập: cookie hết hạn sau 30 phút không thao tác. Mỗi phút hệ thống so khớp `tem_bao_mat`, nên khi quản trị khóa tài khoản hoặc đặt lại mật khẩu, phiên cũ mất hiệu lực trong tối đa 1 phút.

### 9.2. Đăng ký → xét duyệt → phát vé → ra vào cổng → có mặt (luồng chính)

```
LỚP (M04)                 ĐẠI ĐỘI (M05)          TIỂU ĐOÀN (M06, M07) / HỌC VIỆN (M07)   ĐẠI ĐỘI (M08)            VỆ BINH (M09)
─────────                 ─────────────          ─────────────────────────────────────   ─────────────            ─────────────
1 Thêm đơn nháp
  RANGOAI | TRANHTHU
  trangthai_duyet = 0
  QuyTac: chỉ tiêu lớp/ngày, khung giờ
2 Gửi tất cả  = 1  ───►  3 Xét duyệt
                            ch_c / ch_pheduyet = người ký
                            ├ không duyệt → 5 (lý do vào NHATKYHD)
                            └ đồng ý:
                              ra ngoài: 4 ──────────────────────────────────────────►  5 Phát vé
                              tranh thủ: 2 ──────────► 4 TT Bắc: ch_d, = 4               CAPPHATGIAY + GIAYRAVAO(đang cấp)
                                                       TT Nam: ch_d, = 3 → thutruong_hv  tranh thủ: kèm giấy nghỉ phép so_giaynp
                                                       Ngoại ngữ: tiểu đoàn lập
                                                       THINGOAINGU + CT_THINGOAINGU (= 3)
                                                       Học viện duyệt cả công văn (= 4) ──► ra cổng bằng công văn, không vé
                                                                                          6 Ra cổng: LUOTRAVAO(huongdi=1), tích kê ở cổng
                                                                                          7 Vào cổng: LUOTRAVAO(huongdi=2), trả tích kê
                                                                   ĐẠI ĐỘI (M08) ◄─────── 8 Xác nhận có mặt: LUOTRAVAO(huongdi=3, so_phutmuon),
                                                                                            thu vé về tủ; muộn → VIPHAM "Về muộn"
```

Chi tiết từng bước trong mã:

**Bước 1. Thêm đơn nháp**: `GET /DangKy/Them` hiển thị form (tranh thủ có thêm ô chọn tỉnh). `POST /DangKy/Luu` → `DangKyService.LuuAsync`:

- Học viên phải thuộc lớp của tài khoản. Ra ngoài tạo dòng RANGOAI; tranh thủ tạo dòng TRANHTHU với số giấy nghỉ phép mới `NP{yy}-{đại đội}-{số}` và `diadiem_tt` dạng "Tỉnh, địa chỉ chi tiết". `trangthai_duyet = 0`, `ma_nd`, `ten_nd` là tài khoản lớp.
- Gọi `QuyTacService.KiemTraAsync`, kết quả chia hai loại:
  - **Lỗi** (chặn lưu): giờ về trước giờ đi, ngoài khung giờ (cấu hình `QuyDinh`, giờ riêng của đại đội nếu có), vượt chỉ tiêu vé của lớp trong ngày, trùng thời gian với đơn khác, quá số lần trong tháng.
  - **Cảnh báo** (cho lưu nếu xác nhận): ra ngoài ngày nghỉ không vào thứ Bảy/Chủ nhật, có vi phạm trong 30 ngày.
- Còn cảnh báo mà chưa tích "xác nhận" thì form hiện lại kèm cảnh báo. Đủ điều kiện thì lưu và ghi nhật ký.

**Bước 2. Gửi**: `POST /DanhSachDeNghi/Gui` → `GuiDanhSachAsync` kiểm tra lại mọi đơn nháp của lớp rồi đặt `trangthai_duyet = 1` cho tất cả, ghi nhật ký "Gửi đại đội". Từ đây lớp không sửa được nữa.

**Bước 3. Đại đội xét duyệt**: `GET /XetDuyet` → `XetDuyetService` lấy các đơn chờ đại đội, kèm **đề xuất** (`QuyTacService.DeXuatAsync`) và chỉ tiêu vé từng lớp theo ngày. `POST /XetDuyet/QuyetDinh` (chọn nhiều đơn) → `QuyetDinhAsync(vm, CapDonVi.DaiDoi)`:

- Thiếu người ký, hoặc không duyệt mà thiếu lý do → báo lỗi. Ô người ký tự điền tên đã ký lần trước của tài khoản (đọc từ NHATKYHD).
- Đồng ý một đơn mà hệ thống "Không đề nghị" → trả `KetQua.XacNhan`, controller hiển thị `XacNhanQuyetDinh.cshtml`. Người duyệt xác nhận thì form gửi lại với `BoQuaDeXuat = true`.
- `DangKyTruyVanService.GhiDuyetAsync` ghi người ký vào cột của cấp đó và đặt `trangthai_duyet` mới (chờ cấp kế tiếp, đã duyệt hoặc không duyệt); NHATKYHD ghi dòng "Duyệt"/"Không duyệt" kèm lý do.

**Bước 4. Tiểu đoàn, Học viện**: `PheDuyetController` gọi cùng `QuyetDinhAsync` với cấp 3 hoặc 4. Thi ngoại ngữ: tài khoản tiểu đoàn ở M06 `POST /TongHop/LapCongVan` → `TongHopService.LapCongVanAsync` tạo THINGOAINGU (người ký `chihuy_d`, chờ Học viện) và CT_THINGOAINGU cho từng học viên được chọn; Học viện duyệt một lần cho cả công văn. `GET /TongHop/InCongVan?so=...` in công văn kèm danh sách.

**Bước 5. Phát vé**: `GET /CapGiay` liệt kê đơn đã duyệt chưa phát vé kèm danh sách vé đang trong tủ. `POST /CapGiay/Cap` → `GiayToService.CapVeAsync` chọn một vé trong tủ (`trangthai_giay = 0`), tạo CAPPHATGIAY (`ma_rangoai` hoặc `so_giaynp`) và chuyển vé sang "đang cấp". Tranh thủ in giấy nghỉ phép tại `/CapGiay/InGiayTranhThu/{mã đơn}`. Thi ngoại ngữ không qua bước này.

**Bước 6–7. Ra vào cổng**: vệ binh nhập số vé, số giấy nghỉ phép hoặc mã học viên tại `GET /LuotRaVao?ma=...`. `RaVaoService.KiemTraAsync` tìm đơn còn hiệu lực và đúng ngày, xác định hướng: chưa ra thì là **ra**, đã ra thì là **vào**. Cổng **không** kiểm soát giờ. `POST /LuotRaVao/Ghi` → `GhiLuotAsync`:

- Không đạt kiểm tra giấy tờ, lễ tiết, tác phong khi ra → lập VIPHAM, **không** cho ra.
- Ghi LUOTRAVAO (giờ máy chủ, không cho nhập tay, `nguoi_ghi` là tên người dùng); lượt ra chuyển tích kê sang "đang giữ ở cổng", lượt vào trả lại.

**Bước 8. Xác nhận có mặt**: tab "Xác nhận có mặt" ở M08, `POST /CapGiay/XacNhanCoMat` → `GiayToService.XacNhanCoMatAsync` ghi LUOTRAVAO `huongdi = 3` kèm `so_phutmuon`, đặt `CAPPHATGIAY.thoigian_thu`, đưa vé về tủ. Có mặt muộn thì tự thêm VIPHAM "Về muộn" gắn với lượt đó. Trạng thái tính ra là "Hoàn thành". Nếu học viên nhận vé mà không ra, đại đội dùng "Thu vé" (`POST /CapGiay/ThuHoi`), trạng thái là "Không ra". Nếu ra mà quá giờ chưa vào, trạng thái là "Quá giờ, chưa vào", hiển thị ở M11 (sai lệch) và M13 (cảnh báo).

### 9.3. Một request POST đi qua những đâu (ví dụ ghi lượt vào)

```
POST /LuotRaVao/Ghi  (MaDk=R12, Huong=2, DatYeuCau=true, __RequestVerificationToken=...)
 1. TieuDeBaoMatMiddleware               gắn tiêu đề bảo mật cho phản hồi
 2. Routing                              → LuotRaVaoController.Ghi
 3. Authentication                       cookie → User (vebinh, nhóm Vệ binh, đơn vị VB)
 4. Authorization                        [QuyenMoDun(M09, CapNhat)] → PHANQUYEN có (Vệ binh, "M09C") → cho qua
 5. AutoValidateAntiforgeryToken         token hợp lệ? (không → 400)
 6. Model binding + ModelState           form → GhiLuotViewModel
 7. RaVaoService.GhiLuotAsync            nghiệp vụ, thêm LuotRaVao (+ ViPham) + NhatKy.Ghi(...)
 8. ApplicationDbContext.SaveChangesAsync tính chuỗi băm nhật ký → một giao dịch INSERT
 9. Controller                           BaoThanhCong("Đã ghi lượt vào ...") → Redirect /LuotRaVao
10. GET /LuotRaVao                       trang mới hiển thị thông báo (_Notification)
 (Nếu bước 7–8 lỗi ràng buộc CSDL → GhiLoiNghiepVuFilter đổi thành thông báo thân thiện)
```

### 9.4. Nhật ký và kiểm tra toàn vẹn (M14)

```
Service gọi _nhatKy.Ghi(hanh_dong, bang, khoa, giá trị cũ, giá trị mới, lý do)
   → thêm NhatKy vào DbContext (chưa lưu)
SaveChangesAsync (ghi đè trong ApplicationDbContext)
   → ma_bam_noi_tiep[n] = SHA256( ma_bam[n-1] | ten_dn | tg | hanh_dong | bang_tac_dong | khoa_ban_ghi | gia_tri_cu | gia_tri_moi | may_truy_cap | ly_do )
   → dữ liệu nghiệp vụ và nhật ký được lưu cùng một giao dịch

M14 "Kiểm tra toàn vẹn": NhatKyService.KiemTraToanVenAsync
   → duyệt từ dòng đầu, tính lại từng mã băm, gặp dòng sai đầu tiên → báo số dòng bị sửa
```

Nhật ký không chứa mật khẩu, chuỗi băm mật khẩu hay tem bảo mật. Có kiểm thử tự động `NhatKy_KhongGhiMatKhau` để kiểm tra điều này.

### 9.5. Sao lưu, phục hồi (M15)

```
Tạo bản sao lưu: SaoLuuService.TaoAsync
   đọc mọi bảng nghiệp vụ → JSON → tính SHA-256 → App_Data/SaoLuu/saoluu_0001_yyyyMMdd_HHmmss.json
   (giữ tối đa 20 bản, ghi nhật ký)

Phục hồi: GET /SaoLuu/XacNhan → nhập lý do (bắt buộc) → POST
   1. Kiểm tra mã băm tệp (sai → từ chối: tệp bị sửa hoặc giả)
   2. Tự sao lưu dữ liệu hiện tại
   3. Mở giao dịch: xóa dữ liệu theo thứ tự bảng con → bảng cha, chèn lại từ tệp
      (SQL Server: SET IDENTITY_INSERT với tên bảng trong danh sách cho phép)
   4. Commit, ghi nhật ký "Phục hồi" kèm lý do
```

### 9.6. Phân quyền động (M01)

Quản trị sửa ma trận ở `/PhanQuyen` → `PhanQuyenController.Luu` → `TaiKhoanService` ghi lại bảng `phan_quyen` và xóa bộ nhớ đệm của `PhanQuyenService`. Request kế tiếp của mọi người dùng dùng ngay ma trận mới, cả cho menu lẫn kiểm tra quyền phía máy chủ, không cần khởi động lại.

---

## 10. Kiểm thử (`MTAAccess.Tests/`)

| Tệp | Nội dung |
|---|---|
| `MtaWebFactory.cs` | Khởi chạy ứng dụng thật trong bộ nhớ (chế độ Demo, tệp SQLite tạm). Có hàm `DangNhapAsync` và `GuiFormAsync`: mở trang để lấy anti-forgery token rồi gửi form như trình duyệt |
| `KhoiDongVaGiaoDienTests.cs` | Khởi động, 50 màn hình theo tài khoản, các bản in, chạy ngoại tuyến, menu theo quyền, 404, tiêu đề bảo mật |
| `XacThucPhanQuyenTests.cs` | Đăng nhập sai/khóa, đăng xuất, chặn truy cập trái quyền, CSRF, mật khẩu yếu, open redirect, XSS |
| `NghiepVuTests.cs` | Luồng 9.2 từ đầu đến phát vé; ghi lượt ra ở cổng và xác nhận có mặt; tìm kiếm, phân trang, báo cáo, CSV |
| `HeThongTests.cs` | Nhật ký không có mật khẩu, lịch sử đăng nhập, phát hiện sửa nhật ký, sao lưu/phục hồi |
| `KhongCoSqlServerTests.cs` | Cấu hình SQL Server nhưng không có máy chủ → tự chạy Demo |
| `TienIchTests.cs` | Kiểm thử đơn vị các hàm tiện ích |

Chạy: `dotnet test` (kết quả hiện tại 110/110 đạt).

---

## 11. Gợi ý trình bày (5–7 phút)

1. **Mục tiêu và công nghệ**: ASP.NET Core MVC .NET 8, EF Core, Identity, SQL Server/SQLite.
2. **Kiến trúc**: vẽ sơ đồ mục 1.2. Nhấn mạnh controller mỏng, service chứa nghiệp vụ, DI.
3. **CSDL**: 18 bảng theo ERD của báo cáo (tên bảng, tên cột trong mã trùng sơ đồ). Vé dùng lại theo định mức, trạng thái đơn được tính, không lưu (mục 4.3).
4. **Demo luồng chính** (mục 9.2): đăng nhập lần lượt `lt.cntta59` → `c159` (duyệt, phát vé) → `vebinh` (ra, vào) → `c159` (xác nhận có mặt).
5. **An toàn**: phân quyền phía máy chủ (thử gõ URL `/SaoLuu` bằng tài khoản vệ binh), CSRF, chuỗi băm nhật ký (M14 kiểm tra toàn vẹn), sao lưu có mã băm.
6. **Kiểm thử**: chạy `dotnet test` trực tiếp.
