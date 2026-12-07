# Đối chiếu mã nguồn với ERD 18 bảng

Giảng viên yêu cầu mã nguồn và cấu trúc CSDL khớp với quyển báo cáo (tên bảng, tên trường, sơ đồ). Từ ngày 07/12/2026 nhóm chọn **ERD 18 bảng** của báo cáo làm CSDL chính thức. Mã nguồn đã sửa theo đúng tên bảng, tên cột của ERD. Từ điển dữ liệu đầy đủ và các chỗ ERD chưa có ở [CSDL.md](CSDL.md); sơ đồ ở [SoDo/ERD.png](SoDo/ERD.png).

Nơi định nghĩa trong mã:

- Tên bảng, tên cột, kiểu, khóa, ràng buộc: Fluent API trong `MTAAccess.Web/Data/Configurations` (`ToChucConfiguration.cs`, `HeThongConfiguration.cs`, `NghiepVuConfiguration.cs`). Mọi cột đặt tên tường minh bằng `HasColumnName`.
- Lược đồ sinh ra: Migration `Data/Migrations/*_KhoiTao.cs` và script `Database/Schema/01_tao_bang.sql` (SQL Server).
- Dữ liệu mẫu: `Data/Seed/DuLieuMauSeeder.cs`, script `Database/SeedData/02_du_lieu_mau.sql`.
- Quy định nghiệp vụ không có bảng (tỷ lệ vé, khung giờ, năm nhập học, ngưỡng): `appsettings.json`, mục `QuyDinh`, lớp `Extensions/QuyDinh.cs`.

## 1. Bảng và lớp tương ứng

| Bảng | Lớp C# (`Models`) | Ghi chú |
|---|---|---|
| DONVI | `DonVi` | Cây đơn vị, `cap_donvi` 1 đến 5 |
| CAPBAC, CHUCVU | `CapBac`, `ChucVu` | Danh mục |
| HOCVIEN | `HocVien` | Thuộc tính `HoTen` ánh xạ cột `ten_hv`, `MaLop` ánh xạ `ma_donvi` |
| RANGOAI | `RaNgoai` | Đơn ra ngoài, khóa `ma_rangoai` tự tăng |
| TRANHTHU | `TranhThu` | Khóa là số giấy nghỉ phép `so_giaynp` |
| THINGOAINGU, CT_THINGOAINGU | `ThiNgoaiNgu`, `CtThiNgoaiNgu` | Công văn và danh sách học viên |
| GIAYRAVAO | `GiayRaVao` | Vé của đại đội, dùng lại |
| CAPPHATGIAY | `CapPhatGiay` | Một lần phát vé cho đúng một đơn RANGOAI hoặc TRANHTHU |
| LUOTRAVAO | `LuotRaVao` | Lượt ra (1), vào (2) ở cổng và có mặt ở đại đội (3) |
| VIPHAM | `ViPham` | Lưu thẳng tên và mức độ vi phạm |
| NGUOIDUNG | `NguoiDung : IdentityUser<int>` | Mỗi đơn vị một tài khoản; cột Identity ở mục 2 |
| NHOMND, QUYEN, PHANQUYEN | `NhomQuyen`, `Quyen`, `PhanQuyen` | Mỗi mô đun 2 quyền: "Mxx" xem, "MxxC" cập nhật |
| LSDANGNHAP | `LichSuDangNhap` | Phiên đăng nhập thành công và giờ đăng xuất |
| NHATKYHD | `NhatKy` | Chỉ thêm, chuỗi băm SHA-256 nối tiếp ở `ma_kiemtra` |

Ba bảng phụ của Identity: NGUOIDUNG_CLAIM, NGUOIDUNG_DANGNHAP_NGOAI, NGUOIDUNG_TOKEN (luôn rỗng).

Ba loại đơn được gom thành lớp miền `Models/NghiepVu/DangKy` (không phải bảng) để màn hình duyệt, phát vé, cổng dùng chung. Mã đơn trên giao diện: `R{ma_rangoai}`, `T{so_giaynp}`, `N` + mã hóa (`so_congvan`, `ma_hv`).

## 2. Cột Identity của bảng NGUOIDUNG

| Thuộc tính Identity | Cột | Ghi chú |
|---|---|---|
| `Id` | `ma_nd` | int tự tăng |
| `UserName` | `tendangnhap` | Duy nhất |
| `PasswordHash` | `matkhau` | Chuỗi băm PBKDF2, không lưu mật khẩu gốc |
| `NormalizedUserName` | `tendangnhap_chuanhoa` | Thêm, duy nhất |
| `SecurityStamp`, `ConcurrencyStamp` | `tem_baomat`, `tem_dongbo` | Thêm |
| `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount` | `khoa_den`, `cho_phep_khoa`, `so_lan_sai` | Thêm, khóa tạm 15 phút sau 5 lần sai |
| `TenNd`, `CapBac`, `ChucVu`, `MaDv`, `TinhTrang` | `ten_nd`, `capbac`, `chucvu`, `donvi`, `tinhtrang` | Có trong ERD |
| `NhomQuyen` | `ma_nhom` | Thêm, FK NHOMND |

Email, số điện thoại, xác thực hai lớp của Identity được bỏ khỏi bảng (`Ignore`).

## 3. Ràng buộc kiểm tra và chỉ mục duy nhất

| Bảng | Ràng buộc |
|---|---|
| DONVI | `cap_donvi BETWEEN 1 AND 5` |
| RANGOAI | `loai_rangoai IN (1, 2)`, `thoigian_vao > thoigian_ra`, `trangthai_duyet BETWEEN 0 AND 5` |
| TRANHTHU | `thoigian_traphep > thoigian_nghi`, `trangthai_duyet BETWEEN 0 AND 5` |
| THINGOAINGU, CT_THINGOAINGU | `trangthai_duyet BETWEEN 0 AND 5`; `thoigian_ve > thoigian_di` |
| GIAYRAVAO | `loaigiay = 1`, `trangthai_giay BETWEEN 0 AND 3`, `trangthai_tichke BETWEEN 0 AND 2` |
| CAPPHATGIAY | Có đúng một trong `ma_rangoai`, `so_giaynp`; `thoigian_thu >= thoigian_cap`; UQ `so_giay` khi chưa thu (một vé không phát hai lần cùng lúc) |
| LUOTRAVAO | Có đúng một trong `ma_lancap`, `so_congvan`; `huongdi IN (1, 2, 3)`; `so_phutmuon >= 0`; UQ (`ma_lancap`, `huongdi`) và (`so_congvan`, `ma_hv`, `huongdi`) |
| VIPHAM | `mucdo BETWEEN 1 AND 3` |
| NGUOIDUNG | `tinhtrang IN (0, 1)`; UQ `tendangnhap` |

## 4. Dữ liệu không lưu mà tính

- **Trạng thái chi tiết của đơn** (đã phát vé chưa ra, đang ở ngoài, quá giờ, đã vào cổng chưa có mặt, hoàn thành, không ra) tính từ `trangthai_duyet`, CAPPHATGIAY và LUOTRAVAO (`TrangThaiDangKyCalculator`).
- **Thời điểm duyệt, lý do không duyệt, dòng thời gian của đơn** đọc từ NHATKYHD.
- **Năm học, định mức vé, chỉ tiêu lớp** tính từ cấu hình `QuyDinh` và số học viên của đơn vị (`QuyTacService`).
- **Miền Bắc, miền Nam của tranh thủ** suy ra từ tỉnh đứng đầu `diadiem_tt`.

## 5. Sao lưu

Sao lưu không có bảng riêng: bản sao lưu là tệp JSON gồm toàn bộ 18 bảng kèm mã băm SHA-256 trong `App_Data/SaoLuu`; thao tác sao lưu, phục hồi ghi vào NHATKYHD.
