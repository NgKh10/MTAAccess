# Báo cáo build và kiểm thử

Thời điểm chạy: 07/12/2026 (sau khi chuyển CSDL sang ERD phiên bản 2), môi trường Linux (container phát triển), .NET SDK 8.0.134 (chọn qua `global.json`), runtime ASP.NET Core 8.0.34, các gói EF Core/Identity/Mvc.Testing 8.0.34. Không có SQL Server trong môi trường này: mọi kiểm thử chạy ở chế độ Demo (SQLite).

## 1. Build

Lệnh: `dotnet build --no-incremental` tại thư mục gốc (`MTAAccess.sln`).

```
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:12.22
```

## 2. Kiểm thử tự động

Lệnh: `dotnet test`. Kết quả:

```
Passed!  - Failed:     0, Passed:   111, Skipped:     0, Total:   111, Duration: 1 m 3 s - MTAAccess.Tests.dll (net8.0)
```

Kiểm thử dùng `WebApplicationFactory<Program>`: chạy **ứng dụng thật** trong bộ nhớ (middleware, Identity, phân quyền, Razor, EF Core), mỗi lớp kiểm thử có tệp SQLite và thư mục sao lưu tạm riêng, môi trường Production, không truy cập mạng.

| Nhóm (lớp kiểm thử) | Số ca | Nội dung |
|---|---|---|
| Khởi động, điều hướng, hiển thị Razor (`KhoiDongVaGiaoDienTests`) | 61 | Trang đăng nhập có logo và thông báo dữ liệu giả lập; tài nguyên tĩnh phục vụ cục bộ; chưa đăng nhập bị chuyển về đăng nhập; **49 màn hình** của các tài khoản mẫu hiển thị đủ layout (sidebar, header, statusbar); không có tham chiếu `http(s)://` ra ngoài (chạy ngoại tuyến); menu chỉ hiện mô đun được cấp quyền; các bản in (giấy tranh thủ, công văn thi ngoại ngữ, đơn thi ngoại ngữ, danh sách đại đội, tiểu đoàn, báo cáo); 404 thân thiện không lộ chi tiết lỗi; bản ghi ngoài phạm vi trả 404; tiêu đề bảo mật HTTP |
| Xác thực, phân quyền, an toàn (`XacThucPhanQuyenTests`) | 14 | Đăng nhập sai báo lỗi chung; sai 5 lần bị tạm khóa (kể cả nhập đúng sau đó); đăng nhập, đăng xuất hủy phiên; 6 trường hợp vai trò không có quyền bị máy chủ từ chối; gọi thẳng URL thao tác ghi không có quyền bị chặn; POST thiếu mã chống giả mạo trả 400; mật khẩu yếu bị từ chối; `ReturnUrl` ra ngoài bị bỏ qua (chống open redirect); nội dung người dùng được mã hóa HTML (XSS) |
| Nghiệp vụ trên dữ liệu giả lập (`NghiepVuTests`) | 11 | Quy trình đầy đủ: lớp lập đơn nháp (thời gian về trước đi bị từ chối; kiểm tra chỉ tiêu vé của lớp) → gửi tất cả → tài khoản lớp tự duyệt bị chặn → đại đội duyệt (thiếu người ký bị từ chối) → phát vé từ tủ → kiểm tra nhật ký CAPPHATGIAY; vệ binh ghi lượt ra (tích kê chuyển "đang giữ ở cổng"), đại đội xác nhận có mặt (vé về tủ, đơn hoàn thành); không duyệt bắt buộc lý do; tìm kiếm, lọc, phân trang (kể cả trang vượt giới hạn); 5 dạng báo cáo; xuất CSV có BOM; dashboard |
| Hệ thống (`HeThongTests`) | 9 | Dữ liệu mẫu đủ 4 tiểu đoàn, 15 đại đội, mỗi đơn vị một tài khoản, chuỗi băm nhật ký mẫu đúng; CSDL có đúng 18 bảng của ERD (cộng 3 bảng phụ Identity); mỗi mô đun 2 quyền "Mxx", "MxxC" và phân quyền mặc định đúng; nhật ký không chứa mật khẩu hay chuỗi băm mật khẩu; LSDANGNHAP ghi phiên thành công kèm giờ đăng xuất, lần nhập sai ghi NHATKYHD; sửa nhật ký ngoài chương trình bị phát hiện đúng dòng; sao lưu → sửa dữ liệu → phục hồi đưa dữ liệu về như cũ và tự sao lưu trước khi phục hồi; phục hồi thiếu lý do bị từ chối; tệp sao lưu giả mạo không được phục hồi |
| Không có SQL Server (`KhongCoSqlServerTests`) | 1 | Cấu hình SqlServer nhưng không có chuỗi kết nối: ứng dụng vẫn khởi động, tự chuyển Demo |
| Tiện ích (`TienIchTests`) | 15 | Chống chèn công thức CSV, giữ tiếng Việt; BOM; phân trang; định dạng thời lượng; đầu tuần |
| **Tổng** | **111** | **111 đạt, 0 lỗi, 0 bỏ qua** |

## 3. Phát hành

Lệnh: `dotnet publish MTAAccess.Web -c Release -o ./publish`: thành công. Chạy thử bản phát hành (`dotnet MTAAccess.Web.dll`, môi trường Production, chế độ Demo): đăng nhập `c155` trả 302 về trang chủ; `/`, `/CapGiay`, `/CapGiay?tab=comat`, `/GiayRaVao`, `/XetDuyet`, `/BaoCao?tab=giay`, `/DieuHanh`, `/ViPham` trả 200; đường dẫn không tồn tại trả 404. Nhật ký khởi động chỉ có một cảnh báo: khóa bảo vệ dữ liệu lưu chưa mã hóa (chấp nhận cho demo, xem `TinhTrangChucNang.md`).

## 4b. Dữ liệu mẫu 15 đại đội và script SQL Server (07/12/2026)

Bộ sinh dữ liệu giả lập được viết lại theo cơ cấu 4 tiểu đoàn, 15 đại đội, 49 lớp, 1.348 học viên, 71 tài khoản (mỗi đơn vị một tài khoản). Kiểm thử được đổi sang tài khoản mới (`lt.cntta59`, `c158`, `c159`…); thêm ca `DuLieuMau_CoCauDonVi_VaChuoiBamNhatKyDung` kiểm tra cơ cấu đơn vị, số tài khoản và chuỗi băm của toàn bộ 2.972 dòng nhật ký mẫu. Nhật ký mẫu nay ghi một lần rồi tính chuỗi băm theo thứ tự `ma_nk` (nhanh hơn ghi từng dòng). Kết quả 111/111 đạt. Script gộp `Database/MTAAccess_SqlServer.sql` (tạo CSDL + bảng + dữ liệu) sinh từ cùng bộ dữ liệu, **chưa chạy thử trên SQL Server thật** (máy kiểm thử không có SQL Server).

## 4. Chuyển CSDL sang ERD 18 bảng của nhóm (07/12/2026)

Nhóm chọn ERD 18 bảng của báo cáo làm CSDL chính thức thay cho ERD phiên bản 2. Thực thể, cấu hình EF Core, dịch vụ, giao diện được sửa theo [CSDL.md](CSDL.md); migration `KhoiTao`, `01_tao_bang.sql` (18 bảng + 3 bảng phụ Identity) và `02_du_lieu_mau.sql` được tạo lại. Dữ liệu mẫu ghi thêm nhật ký duyệt (282 dòng NHATKYHD) vì thời điểm duyệt và lý do không duyệt nay đọc từ nhật ký. Kiểm thử được sửa theo mã đơn dạng chuỗi (`R…`, `T…`, `N…`) và màn hình mới; thêm 2 ca kiểm tra danh sách bảng và quyền. Khi chạy lại, kiểm thử phát hiện một lỗi có sẵn và đã sửa: ghi nhiều dòng nhật ký trong một lần lưu có thể làm chuỗi băm sai thứ tự (EF không bảo đảm thứ tự chèn), nay các dòng được ghi lần lượt trong cùng giao dịch. Kết quả: 110/110 đạt.

## 4a. Chuyển CSDL sang ERD phiên bản 2 (07/12/2026, đã thay bằng mục 4)

Toàn bộ thực thể, cấu hình EF Core và dịch vụ được sửa theo tài liệu CSDL phiên bản 2 (nay đã bỏ). Migration `KhoiTao` được tạo lại; script `01_tao_bang.sql` có 25 bảng nghiệp vụ và 3 bảng kỹ thuật của Identity; `02_du_lieu_mau.sql` sinh lại từ bộ dữ liệu giả lập mới (9 đơn vị, 48 học viên, 10 tài khoản, 18 vé đúng định mức 40% của khóa năm thứ 4, 6 tuần lịch sử). Kiểm thử cũ được sửa theo tài khoản mới (`d1` thay `d1.troly`, `d1.chihuy`; bỏ `vebinh2`) và màn hình mới (khung giờ, tỷ lệ vé, phát vé, xác nhận có mặt, lịch sử đăng nhập); thêm 20 ca mới. Các ca mới phát hiện và đã sửa 3 lỗi: trang in gọi từ controller khác không tìm thấy phần đầu trang in, đường dẫn in công văn có dấu `/` trong số công văn, và lấy chức vụ khi in danh sách đại đội.

Trong chế độ Demo, cột `decimal` (tỷ lệ vé) được lưu dạng số thực vì SQLite lưu decimal dạng chuỗi làm sai ràng buộc CHECK; SQL Server giữ `decimal(5,2)`.

## 5. Chuyển từ .NET 10 về .NET 8

Đổi `TargetFramework` sang `net8.0`, gói 10.0.15 sang 8.0.34, thêm `global.json`. Mã nguồn biên dịch được với C# 12 không cần sửa. Migration `KhoiTao` được tạo lại bằng `dotnet-ef` 8.0.34; script `01_tao_bang.sql` khi đó có 24 bảng theo N03 và cùng định nghĩa cột, ràng buộc như bản trước (chỉ khác mã migration và dấu `GO`).

## 6. Chưa kiểm thử

- Chế độ SQL Server trên máy có SQL Server/LocalDB (môi trường không có).
- Mở và chạy bằng Visual Studio trên Windows.
- Hành vi JavaScript phía trình duyệt bằng công cụ tự động.
