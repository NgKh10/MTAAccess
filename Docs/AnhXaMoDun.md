# Ánh xạ mô đun – Controller – Service – View – Bảng dữ liệu

Tên mô đun và thứ tự trên menu theo bản HTML gốc (đã thống nhất). Quyền được kiểm tra bằng `[QuyenMoDun(Mxx, Muc)]`: `Xem` cho GET, `CapNhat` cho thao tác ghi.

| Mô đun | Tên trên menu | Controller (action chính) | Service | View | Bảng dữ liệu |
|---|---|---|---|---|---|
| – | Trang làm việc | `DashboardController` (Index) | `IDashboardService` | `Dashboard/Index` | đọc tổng hợp mọi bảng nghiệp vụ |
| – | Đăng nhập, đổi mật khẩu | `AccountController` (Login, Logout, DoiMatKhau, AccessDenied) | `ITaiKhoanService` (+ `SignInManager`) | `Account/*`, `_LoginLayout` | `NGUOIDUNG`, `LSDANGNHAP`, `NHATKYHD` (lần nhập sai) |
| M01 | Tài khoản, phân quyền | `TaiKhoanController` (Index, Them, Sua, Luu, DatLaiMatKhau, Khoa), `PhanQuyenController` (Index, Luu) | `ITaiKhoanService`, `IPhanQuyenService` | `TaiKhoan/*`, `PhanQuyen/Index` | `NGUOIDUNG` (theo đơn vị), `NHOMND`, `QUYEN` (Mxx, MxxC), `PHANQUYEN` |
| M02 | Danh mục | `DonViController`, `DanhMucController` (Index tab cấp bậc, chức vụ, quy định; Ten, XoaTen) | `IDanhMucService` | `DonVi/*`, `DanhMuc/*` | `DONVI`, `CAPBAC`, `CHUCVU`; quy định (tỷ lệ vé, khung giờ, năm nhập học) chỉ đọc từ cấu hình `QuyDinh` |
| M03 | Học viên | `HocVienController` (Index, Them, Sua, Luu, Xoa) | `INhanSuService` | `HocVien/*` | `HOCVIEN` |
| M04 | Đăng ký ra ngoài | `DanhSachDeNghiController` (Index tab nháp / đã gửi, Gui), `DangKyController` (Them, Sua, Luu, Xoa, ChiTiet) | `IDangKyService`, `IQuyTacService`, `ITinhThanhService` (tỉnh cho tranh thủ, có danh sách dự phòng) | `DanhSachDeNghi/Index`, `DangKy/Form`, `DangKy/ChiTiet` | `RANGOAI`, `TRANHTHU` (`trangthai_duyet` 0 → 1) |
| M05 | Xét duyệt của Đại đội | `XetDuyetController` (Index, QuyetDinh, InDanhSach) | `IXetDuyetService` | `XetDuyet/Index`, `Shared/XacNhanQuyetDinh`, `BanIn/DanhSach` | `RANGOAI.ch_c`, `TRANHTHU.ch_pheduyet`, `trangthai_duyet`, `NHATKYHD` |
| M06 | Tổng hợp của Tiểu đoàn | `TongHopController` (Index, InDanhSach, InDon, LapCongVan, InCongVan) | `ITongHopService` | `TongHop/Index`, `BanIn/DanhSach`, `BanIn/DonNgoaiNgu` | `THINGOAINGU`, `CT_THINGOAINGU`, đọc `RANGOAI`, `TRANHTHU` |
| M07 | Phê duyệt các cấp | `PheDuyetController` (Index, QuyetDinh) | `IXetDuyetService` | `PheDuyet/Index` | `TRANHTHU.ch_d`, `TRANHTHU.thutruong_hv`, `THINGOAINGU.thutruong_hocvien`, `trangthai_duyet`, `NHATKYHD` |
| M08 | Giấy tờ ra vào | `CapGiayController` (Index tab phát vé / xác nhận có mặt, Cap, XacNhanCoMat, ThuHoi, BaoMat, InGiayTranhThu), `GiayRaVaoController` (tủ vé, BoSung, TimThay) | `IGiayToService` | `CapGiay/*`, `GiayRaVao/*`, `BanIn/GiayTranhThu` | `GIAYRAVAO`, `CAPPHATGIAY`, `LUOTRAVAO` (huongdi = 3), `VIPHAM` (về muộn) |
| M09 | Ra vào cổng | `LuotRaVaoController` (Index tra số vé / số giấy nghỉ phép / mã học viên, Ghi) | `IRaVaoService` | `LuotRaVao/Index`, `_KetQuaKiemTra` | `LUOTRAVAO`, `GIAYRAVAO.trangthai_tichke`, `VIPHAM` |
| M10 | Lịch sử ra vào | `LichSuController` (Index, XuatCsv, TraCuu, HoSo) | `ILichSuService` | `LichSu/*` | `RANGOAI`, `TRANHTHU`, `CT_THINGOAINGU`, `CAPPHATGIAY`, `LUOTRAVAO`, `VIPHAM` |
| M11 | Vi phạm và sai lệch | `ViPhamController` (Index, Them) | `IViPhamService` | `ViPham/*` | `VIPHAM` |
| M12 | Thống kê, báo cáo | `BaoCaoController` (Index, In, XuatCsv) | `IBaoCaoService` | `BaoCao/Index`, `_BangBaoCao`, `BanIn/BaoCao` | đọc tổng hợp; báo cáo vé so với định mức |
| M13 | Hỗ trợ ra quyết định | `DieuHanhController` (Index, LuuThamSo) | `IDieuHanhService` | `DieuHanh/Index` | ngưỡng trong cấu hình `QuyDinh:ThamSo`; tổng hợp đơn, vi phạm, chỉ tiêu, tủ vé |
| M14 | Nhật ký hệ thống | `NhatKyController` (Index tab hoạt động / đăng nhập, ChiTiet, KiemTra) | `INhatKyService` | `NhatKy/*` | `NHATKYHD`, `LSDANGNHAP` |
| M15 | Sao lưu, phục hồi | `SaoLuuController` (Tao, TuDong, TaiVe, XuatHienTai, Xoa, XacNhan, PhucHoiTuTep) | `ISaoLuuService` | `SaoLuu/*` | toàn bộ 18 bảng; tệp `App_Data/SaoLuu/*.json` |
| – | Trang lỗi | `LoiController` (`/Loi/{ma}`) | – | `Loi/Index` | – |

Dịch vụ dùng chung: `INguoiDungHienTai` (người dùng, đơn vị từ claims), `IPhamViService` (cây đơn vị, phạm vi dữ liệu), `IDangKyTruyVanService` + `TrangThaiDangKyCalculator` (tính trạng thái đơn từ phê duyệt, cấp phát vé, lượt ra vào và giờ có mặt), `IQuyTacService` (năm học, tỷ lệ vé, định mức tủ vé, chỉ tiêu lớp theo ngày, khung giờ, giới hạn lần/tháng, vi phạm gần đây → cảnh báo và đề xuất).

## Nhóm quyền mặc định (dữ liệu mẫu, sửa được ở M01)

| Nhóm | Cập nhật (C) | Chỉ xem (X) |
|---|---|---|
| Quản trị hệ thống | M01, M02, M03, M15 | M12, M14 |
| Lớp | M04 | M03, M10 |
| Đại đội | M03, M05, M08, M11 | M10, M12, M13 |
| Tiểu đoàn | M06, M07, M11, M13 | M03, M10, M12 |
| Học viện | M07, M11, M13 | M03, M10, M12 |
| Vệ binh | M09, M11 | – |

Ma trận chính xác nằm trong bảng `PHANQUYEN` và màn hình *Tài khoản, phân quyền → Phân quyền*.
