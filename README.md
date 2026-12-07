# MTA Access – Hệ thống quản lý ra vào học viên dài hạn

Ứng dụng web ASP.NET Core MVC (.NET 8 LTS) phục vụ bài tập lớn môn Hệ thống thông tin, đề tài quản lý ra vào học viên dài hạn tại Học viện Kỹ thuật quân sự.

> Hệ thống thử nghiệm phục vụ học tập, sử dụng **dữ liệu giả lập**. Không kết nối với mạng hay hệ thống nghiệp vụ thật của Học viện. Hệ thống **chưa được đánh giá** theo bất kỳ tiêu chuẩn bảo mật quân sự nào.

## Công nghệ

| Thành phần | Sử dụng |
|---|---|
| Nền tảng | .NET 8 (LTS), ASP.NET Core MVC, Razor View, Tag Helper, View Component |
| Dữ liệu | Entity Framework Core 8: SQL Server (triển khai) hoặc SQLite (chế độ Demo) |
| Xác thực | ASP.NET Core Identity (người dùng ánh xạ vào bảng `NGUOIDUNG`, mỗi đơn vị một tài khoản dùng chung; lịch sử đăng nhập ở `LSDANGNHAP`) |
| Phân quyền | RBAC theo nhóm quyền × chức năng (`NHOMND`, `QUYEN` gồm quyền xem "Mxx" và cập nhật "MxxC", `PHANQUYEN`) + phạm vi dữ liệu theo đơn vị của tài khoản |
| CSDL | 18 bảng theo ERD của nhóm, tên bảng và tên cột trùng sơ đồ ([Docs/CSDL.md](Docs/CSDL.md), [Docs/SoDo/ERD.png](Docs/SoDo/ERD.png)); quy định tỷ lệ vé, khung giờ ở `appsettings.json` mục `QuyDinh` |
| Giao diện | HTML/CSS/JS thuần lấy từ bản HTML gốc, jQuery Validation cục bộ. Không dùng CDN |
| Kiểm thử | xUnit + `Microsoft.AspNetCore.Mvc.Testing` (chạy ứng dụng thật trong bộ nhớ) |

## Chạy nhanh (chế độ Demo, không cần SQL Server)

Yêu cầu: .NET SDK 8.0 (`dotnet --version` dạng 8.0.xxx). Tệp `global.json` ghim SDK 8.0 (cho phép mọi bản 8.0.1xx–8.0.4xx mới hơn, ví dụ 8.0.204), nên máy cài nhiều SDK vẫn build bằng .NET 8. Muốn build bằng SDK khác thì sửa hoặc xóa `global.json`.

```bash
dotnet restore
dotnet build
dotnet run --project MTAAccess.Web
```

Mở `http://localhost:5026`. Lần chạy đầu ứng dụng tự tạo tệp `MTAAccess.Web/App_Data/mta_access_demo.db` (SQLite) và nạp dữ liệu giả lập. Không cần Internet.

### Tài khoản mẫu

Mật khẩu mẫu của mọi tài khoản do khóa cấu hình `HeThong:MatKhauMau` quyết định. Trong `appsettings.Development.json` (chỉ dùng khi chạy thử) giá trị là `123456`. Ở môi trường khác khóa này để trống: phải tự đặt qua biến môi trường `HeThong__MatKhauMau` hoặc `dotnet user-secrets` trước lần chạy đầu; nếu để trống, dữ liệu mẫu vẫn được tạo nhưng tài khoản mẫu không có mật khẩu nên chưa đăng nhập được.

| Tài khoản | Vai trò | Phạm vi |
|---|---|---|
Mỗi đơn vị dùng chung một tài khoản (không cấp tài khoản cho từng người). Khi duyệt, người dùng ghi tên người ký vào ô "Người ký".

| Tài khoản | Nhóm quyền | Đơn vị, phạm vi |
|---|---|---|
| `admin` | Quản trị hệ thống | Học viện (M01, M02, M03, M12, M14, M15) |
| `lt.<tên lớp>`, ví dụ `lt.cntta59` | Lớp | 49 lớp, mỗi lớp một tài khoản |
| `c158`, `c159`, `c160`, `c161`, `cclc`, `c258`…`c260`, `c358`…`c361`, `c458`…`c460` | Đại đội | 15 đại đội: xét duyệt, phát vé, xác nhận có mặt, tủ vé |
| `d1`, `d2`, `d3`, `d4` | Tiểu đoàn | Tổng hợp, lập công văn thi ngoại ngữ, phê duyệt cấp tiểu đoàn |
| `vanphong` | Học viện | Toàn Học viện: phê duyệt cấp Học viện |
| `vebinh` | Vệ binh | Tổ vệ binh cổng: soát vé, ghi lượt ra vào |

Tài khoản nên thử trước: `lt.cntta59` (đang có đơn nháp), `lt.cnttb59` và `c159` (đơn chờ đại đội duyệt), `c158`, `d1`, `vanphong` (đơn chờ tiểu đoàn, Học viện), `lt.cnttb58` và `vebinh` (học viên đang ra ngoài hôm nay).

Cơ cấu dữ liệu giả lập: mỗi khối ngành một tiểu đoàn (D1 công nghệ thông tin gồm 158, 159, 160, 161, CLC; D2 vũ khí - đạn 258, 259, 260; D3 cơ điện tử 358, 359, 360, 361; D4 cầu đường - công trình 458, 459, 460). Lớp đặt theo ngành + khóa (Đại đội 159: CNTTA59, CNTTB59, CNTTC59, CNTTD59). Khoảng 1.300 học viên, 24–30 người mỗi lớp, mã học viên = khóa + khối + số lớp + số thứ tự (ví dụ `591205`). Năm nhập học của từng đại đội ở `appsettings.json` (`QuyDinh:NamNhapHoc`): khóa 58 năm 2022 … khóa 61 năm 2025, nên năm học 2026–2027 khóa 58 là năm 5, khóa 61 là năm 2 (năm 1 ngoài phạm vi).

Đặt lại dữ liệu Demo: dừng ứng dụng, xóa thư mục `MTAAccess.Web/App_Data`, chạy lại. Hoặc dùng chức năng *Sao lưu, phục hồi → Khôi phục dữ liệu mẫu*.

## Chạy với SQL Server

1. Đặt chuỗi kết nối (không ghi mật khẩu vào mã nguồn):
   - LocalDB / Windows Authentication: đã có sẵn trong `appsettings.Development.json`.
   - Máy chủ khác: dùng biến môi trường `ConnectionStrings__SqlServer` hoặc `dotnet user-secrets set "ConnectionStrings:SqlServer" "..." --project MTAAccess.Web`.
2. Chọn chế độ: `HeThong__CheDoDuLieu=SqlServer` (hoặc profile *SQL Server (LocalDB)* trong Visual Studio).
3. Chạy ứng dụng: ứng dụng tự áp dụng migration `KhoiTao` và nạp dữ liệu mẫu nếu CSDL trống.

Nếu chọn SqlServer nhưng chuỗi kết nối trống hoặc không kết nối được (chờ tối đa 5 giây), ứng dụng **tự chuyển sang chế độ Demo** và hiển thị lý do trên thanh trạng thái, không dừng lỗi.

Tạo CSDL bằng script trong SSMS (cách nhanh nhất): mở `Database/MTAAccess_SqlServer.sql`, bấm Execute. Script tạo CSDL `MTAAccess`, 18 bảng và nạp toàn bộ dữ liệu giả lập; nếu CSDL đã có bảng thì dừng lại, không ghi đè. Sau đó đặt chế độ SqlServer như trên, ứng dụng thấy CSDL đã có dữ liệu nên không nạp lại.

Hoặc chạy lần lượt `Database/Scripts/00_tao_csdl.sql`, `Database/Schema/01_tao_bang.sql`, `Database/SeedData/02_du_lieu_mau.sql`.

Lệnh EF Core (cần `dotnet tool install --global dotnet-ef --version 8.0.34`):

```bash
dotnet ef migrations add TenMigration --project MTAAccess.Web --output-dir Data/Migrations
dotnet ef migrations script --project MTAAccess.Web -o Database/Schema/01_tao_bang.sql
dotnet run --project MTAAccess.Web -- --xuat-sql-du-lieu-mau Database/SeedData/02_du_lieu_mau.sql
```

## Visual Studio và Visual Studio Code

- **Visual Studio 2022 (17.8 trở lên, có .NET 8 SDK)**: mở `MTAAccess.sln`, chọn profile *Demo (http)* rồi nhấn F5. Không dùng IIS Express.
- **VS Code**: cài tiện ích C# Dev Kit (gợi ý trong `.vscode/extensions.json`), mở thư mục gốc, chọn cấu hình *MTA Access (Demo, không cần SQL Server)* và nhấn F5. Các tác vụ `build`, `test`, `watch`, `publish` có trong `.vscode/tasks.json`.

## Kiểm thử và phát hành

```bash
dotnet test
dotnet publish MTAAccess.Web -c Release -o ./publish
```

Chạy bản phát hành: `cd publish && dotnet MTAAccess.Web.dll` (môi trường Production; đặt `HeThong__MatKhauMau` cho lần chạy đầu nếu muốn có dữ liệu mẫu). Khi triển khai qua HTTPS, đặt `HeThong__BatBuocHttps=true` để bật chuyển hướng HTTPS và HSTS.

## Cấu trúc thư mục

```
MTAAccess.sln
Database/        Schema (tạo bảng), SeedData (dữ liệu giả lập), Scripts (tạo CSDL, sao lưu, truy vấn kiểm tra)
Docs/            CSDL phiên bản 2, kiến trúc, đối chiếu mã với CSDL, ánh xạ mô đun, tình trạng chức năng, báo cáo kiểm thử, giao diện HTML gốc
MTAAccess.Web/   Ứng dụng MVC (Controllers, Models, ViewModels, Views, ViewComponents, Services, Data, Authorization, ...)
MTAAccess.Tests/ Kiểm thử tự động
.vscode/         Cấu hình chạy, gỡ lỗi trong VS Code
```

Tài liệu chi tiết: [Docs/CSDL.md](Docs/CSDL.md) (ERD 18 bảng, từ điển dữ liệu, các chỗ ERD chưa có), [Docs/GiaiThichMaNguon.md](Docs/GiaiThichMaNguon.md) (giải thích từng thành phần và luồng hoạt động), [Docs/KienTruc.md](Docs/KienTruc.md), [Docs/DoiChieuThietKe.md](Docs/DoiChieuThietKe.md), [Docs/AnhXaMoDun.md](Docs/AnhXaMoDun.md), [Docs/TinhTrangChucNang.md](Docs/TinhTrangChucNang.md), [Docs/BaoCaoKiemThu.md](Docs/BaoCaoKiemThu.md).
