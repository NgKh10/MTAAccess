# Cơ sở dữ liệu MTA Access (ERD 18 bảng của nhóm)

**Trạng thái (07/12/2026):** nhóm chọn ERD 18 bảng trong báo cáo làm CSDL chính thức, thay ERD phiên bản 2 (25 bảng) trước đó. Mã nguồn ASP.NET Core (.NET 8) đã sửa theo đúng tên bảng, tên cột của ERD: cấu hình EF Core ở `MTAAccess.Web/Data/Configurations`, Migration `KhoiTao`, script `Database/Schema/01_tao_bang.sql` và dữ liệu mẫu `Database/SeedData/02_du_lieu_mau.sql`. Kiểm thử `CSDL_DungMuoiTamBangTheoERD` kiểm tra danh sách bảng sau mỗi lần sửa.

Sơ đồ: [SoDo/ERD.png](SoDo/ERD.png), bản sửa được [SoDo/ERD.drawio](SoDo/ERD.drawio) (mở bằng draw.io), vẽ lại bằng `python3 Docs/SoDo/ve_erd.py`.

![ERD](SoDo/ERD.png)

## 1. Danh sách bảng

| Nhóm | Bảng |
|---|---|
| Danh mục, tổ chức | DONVI, CAPBAC, CHUCVU, HOCVIEN |
| Đơn và công văn | RANGOAI, TRANHTHU, THINGOAINGU, CT_THINGOAINGU |
| Giấy tờ, ra vào, vi phạm | GIAYRAVAO, CAPPHATGIAY, LUOTRAVAO, VIPHAM |
| Hệ thống | NGUOIDUNG, NHOMND, PHANQUYEN, QUYEN, LSDANGNHAP, NHATKYHD |

Ngoài 18 bảng trên, ASP.NET Core Identity cần 3 bảng kỹ thuật luôn rỗng trong đề tài: NGUOIDUNG_CLAIM, NGUOIDUNG_DANGNHAP_NGOAI, NGUOIDUNG_TOKEN. Có thể ghi chú chúng trong báo cáo là "bảng phụ của thư viện", không cần vẽ vào ERD.

Quy ước: bảng viết hoa liền, cột chữ thường có gạch dưới, đúng như ERD. Thời gian lưu kiểu `datetime`, cắt tới giây.

## 2. Từ điển dữ liệu

Kiểu dữ liệu ghi theo SQL Server (chế độ Demo dùng SQLite với cùng tên bảng, tên cột). Cột ghi "[Thêm]" là cột không có trong ERD gốc (xem mục 3).

### 2.1. DONVI

Cây đơn vị: Học viện, cơ quan, tiểu đoàn, đại đội, lớp.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_donvi | varchar(10) | PK |  | Mã đơn vị |
| ten_donvi | nvarchar(60) |  |  | Tên đơn vị |
| cap_donvi | tinyint |  |  | 1 lớp, 2 đại đội, 3 tiểu đoàn, 4 Học viện, 5 cơ quan (vệ binh) |
| donvi_captren | varchar(10) | FK | có | Đơn vị cấp trên (FK DONVI) |

### 2.2. CAPBAC

Danh mục cấp bậc.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_capbac | tinyint | PK |  | Mã cấp bậc |
| ten_capbac | nvarchar(30) |  |  | Tên cấp bậc |

### 2.3. CHUCVU

Danh mục chức vụ.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_chucvu | tinyint | PK |  | Mã chức vụ |
| ten_chucvu | nvarchar(40) |  |  | Tên chức vụ |

### 2.4. HOCVIEN

Học viên dài hạn.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_hv | varchar(12) | PK |  | Mã học viên |
| ten_hv | nvarchar(50) |  |  | Họ và tên |
| ma_capbac | tinyint | FK |  | FK CAPBAC |
| ma_chucvu | tinyint | FK |  | FK CHUCVU |
| ma_donvi | varchar(10) | FK |  | Lớp của học viên (FK DONVI) |

### 2.5. RANGOAI

Đơn ra ngoài (ngày nghỉ, giờ nghỉ), duyệt đến đại đội.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_rangoai | int (tự tăng) | PK |  | Mã đơn |
| ma_hv | varchar(12) | FK |  | FK HOCVIEN |
| loai_rangoai | tinyint |  |  | 1 ngày nghỉ, 2 giờ nghỉ ngày hành chính |
| ngay_dk | datetime |  |  | Ngày lớp lập đơn |
| thoigian_ra | datetime |  |  | Giờ đi |
| thoigian_vao | datetime |  |  | Giờ phải có mặt |
| diadiem_rn | nvarchar(200) |  |  | Nơi đến |
| lydo_rn | nvarchar(500) |  |  | Lý do |
| ch_c | nvarchar(50) |  | có | Chỉ huy đại đội ký |
| ch_tieudoan | nvarchar(50) |  | có | Chỉ huy tiểu đoàn ký (hiện để trống, xem mục 3) |
| trangthai_duyet | tinyint |  |  | 0 nháp, 1 chờ đại đội, 2 chờ tiểu đoàn, 3 chờ Học viện, 4 đã duyệt, 5 không duyệt |
| ma_nd | int | FK |  | Tài khoản lớp lập đơn (FK NGUOIDUNG) |
| ten_nd | nvarchar(50) |  |  | Tên người lập |

### 2.6. TRANHTHU

Đơn tranh thủ kèm giấy nghỉ phép; miền Bắc duyệt đến tiểu đoàn, miền Nam đến Học viện.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| so_giaynp | varchar(15) | PK |  | Số giấy nghỉ phép NPyy-ddd-nnnn |
| ma_hv | varchar(12) | FK |  | FK HOCVIEN |
| ngaylap | datetime |  |  | Ngày lập |
| thoigian_nghi | datetime |  |  | Giờ đi |
| thoigian_traphep | datetime |  |  | Giờ trả phép |
| diadiem_tt | nvarchar(200) |  |  | "Tỉnh, địa chỉ chi tiết"; tỉnh quyết định miền Bắc/Nam |
| lydo_tt | nvarchar(500) |  |  | Lý do |
| ch_pheduyet | nvarchar(50) |  | có | Chỉ huy đại đội ký |
| ch_d | nvarchar(50) |  | có | Chỉ huy tiểu đoàn ký |
| thutruong_hv | nvarchar(50) |  | có | Thủ trưởng Học viện ký |
| trangthai_duyet | tinyint |  |  | Như RANGOAI |
| ma_nd | int | FK |  | Tài khoản lớp lập (FK NGUOIDUNG) |
| ten_nd | nvarchar(50) |  |  | Tên người lập |

### 2.7. THINGOAINGU

Công văn thi ngoại ngữ do tiểu đoàn lập, Học viện duyệt.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| so_congvan | varchar(20) | PK |  | Số công văn |
| ngay_qd | date |  |  | Ngày quyết định |
| donvi_denghi | varchar(10) | FK |  | Đơn vị đề nghị (FK DONVI) |
| chihuy_d | nvarchar(50) |  | có | Chỉ huy tiểu đoàn ký |
| thutruong_hocvien | nvarchar(50) |  | có | Thủ trưởng Học viện ký |
| trangthai_duyet | tinyint |  |  | 3 chờ Học viện, 4 đã duyệt, 5 không duyệt |
| ma_nd | int | FK |  | Tài khoản tiểu đoàn lập (FK NGUOIDUNG) |
| ten_nd | nvarchar(50) |  |  | Tên người lập |

### 2.8. CT_THINGOAINGU

Học viên trong công văn thi ngoại ngữ.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| so_congvan | varchar(20) | PK, FK |  | FK THINGOAINGU |
| ma_hv | varchar(12) | PK, FK |  | FK HOCVIEN |
| thoigian_di | datetime |  |  | Giờ đi |
| thoigian_ve | datetime |  |  | Giờ về |
| diadiem | nvarchar(200) |  |  | Nơi thi |

### 2.9. GIAYRAVAO

Vé ra vào trong tủ của đại đội, dùng lại nhiều lần.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| so_giay | varchar(12) | PK |  | Số vé |
| loaigiay | tinyint |  |  | 1 vé ra vào |
| donvi | varchar(10) | FK |  | Đại đội giữ vé (FK DONVI) |
| trangthai_giay | tinyint |  |  | 0 trong tủ, 1 đang cấp, 2 mất, 3 hủy |
| trangthai_tichke | tinyint |  |  | 0 còn, 1 đang giữ ở cổng, 2 mất |

### 2.10. CAPPHATGIAY

Mỗi lần phát vé cho một đơn ra ngoài hoặc tranh thủ.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_lancap | int (tự tăng) | PK |  | Mã lần cấp |
| so_giay | varchar(12) | FK |  | FK GIAYRAVAO |
| so_giaynp | varchar(15) | FK | có | Đơn tranh thủ (FK TRANHTHU), hoặc |
| ma_rangoai | int | FK | có | Đơn ra ngoài (FK RANGOAI); có đúng một trong hai |
| nguoicap | nvarchar(50) |  |  | Người phát |
| thoigian_cap | datetime |  |  | Giờ phát |
| thoigian_thu | datetime |  | có | Giờ thu vé về tủ |

### 2.11. LUOTRAVAO

Lượt ra, vào cổng và lượt có mặt ở đại đội.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_luot | int (tự tăng) | PK |  | Mã lượt |
| ma_lancap | int | FK | có | Lần cấp vé (FK CAPPHATGIAY), hoặc |
| so_congvan | varchar(20) | FK | có | Công văn (cùng ma_hv là FK CT_THINGOAINGU); có đúng một trong hai |
| ma_hv | varchar(12) | FK |  | FK HOCVIEN |
| huongdi | tinyint |  |  | 1 ra, 2 vào cổng, 3 có mặt ở đại đội |
| thoigian_ghi | datetime |  |  | Thời điểm |
| nguoi_ghi | nvarchar(50) |  |  | Vệ binh hoặc đại đội ghi |
| so_phutmuon | int |  | có | Số phút muộn (lượt có mặt) |

### 2.12. VIPHAM

Vi phạm của học viên.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_vipham | int (tự tăng) | PK |  | Mã vi phạm |
| ma_hv | varchar(12) | FK |  | FK HOCVIEN |
| ma_luotravao | int | FK | có | Lượt liên quan (FK LUOTRAVAO), có thể trống |
| ten_vipham | nvarchar(200) |  |  | Tên vi phạm (gợi ý: Về muộn, Lễ tiết, tác phong...) |
| mucdo | tinyint |  |  | 1 nhẹ, 2 trung bình, 3 nghiêm trọng |
| ngay_ghinhan | datetime |  |  | Thời điểm ghi |
| ma_nd | int | FK |  | Người ghi (FK NGUOIDUNG) |
| ten_nd | nvarchar(50) |  |  | Tên người ghi |

### 2.13. NGUOIDUNG

Người dùng (mỗi đơn vị một tài khoản dùng chung), ASP.NET Core Identity.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_nd | int (tự tăng) | PK |  | Mã người dùng |
| ten_nd | nvarchar(50) |  |  | Tên hiển thị, ghi vào ten_nd của đơn |
| capbac | nvarchar(30) |  | có | Cấp bậc (chữ) |
| chucvu | nvarchar(40) |  | có | Chức vụ (chữ) |
| donvi | varchar(10) | FK |  | Đơn vị, gốc của phạm vi dữ liệu (FK DONVI) |
| tinhtrang | tinyint |  |  | 1 hoạt động, 0 khóa |
| ma_nhom | tinyint | FK |  | [Thêm] Nhóm người dùng (FK NHOMND) |
| tendangnhap | varchar(30) |  |  | Tên đăng nhập |
| tendangnhap_chuanhoa | varchar(30) |  | có | [Thêm, Identity] Tên đăng nhập viết hoa để tìm |
| matkhau | varchar(200) |  | có | Mật khẩu đã băm (PBKDF2 của Identity), không lưu mật khẩu gốc |
| tem_baomat | varchar(64) |  | có | [Thêm, Identity] Đổi khi đổi mật khẩu, làm mất hiệu lực phiên cũ |
| tem_dongbo | varchar(64) |  | có | [Thêm, Identity] Chống ghi đè đồng thời |
| khoa_den | datetimeoffset |  | có | [Thêm, Identity] Khóa tạm đến thời điểm |
| cho_phep_khoa | bit |  |  | [Thêm, Identity] Có áp dụng khóa tạm |
| so_lan_sai | int |  |  | [Thêm, Identity] Số lần nhập sai liên tiếp |

### 2.14. NHOMND

Nhóm người dùng (vai trò).

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_nhom | tinyint | PK |  | 1 quản trị, 2 lớp, 3 đại đội, 4 tiểu đoàn, 5 Học viện, 6 vệ binh |
| ten_nhom | nvarchar(50) |  |  | Tên nhóm |
| mota | nvarchar(200) |  | có | Mô tả |

### 2.15. PHANQUYEN

Quyền của từng nhóm.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_quyen | varchar(10) | PK, FK |  | FK QUYEN |
| ma_nhom | tinyint | PK, FK |  | FK NHOMND |

### 2.16. QUYEN

Danh mục quyền: mỗi mô đun 2 quyền.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_quyen | varchar(10) | PK |  | "Mxx" là xem, "MxxC" là cập nhật, xử lý |
| ten_quyen | nvarchar(80) |  |  | Tên quyền |
| mota | nvarchar(200) |  | có | Tên mô đun |

### 2.17. LSDANGNHAP

Phiên đăng nhập thành công.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_lsdn | bigint (tự tăng) | PK |  | Mã lần đăng nhập |
| thoigiandangnhap | datetime |  |  | Giờ đăng nhập |
| thoigiandangxuat | datetime |  | có | Giờ đăng xuất |
| ma_nd | int | FK |  | FK NGUOIDUNG |

### 2.18. NHATKYHD

Nhật ký hoạt động (kiểm toán), chuỗi băm chống sửa.

| Cột | Kiểu | Khóa | Cho phép rỗng | Ý nghĩa |
|---|---|---|---|---|
| ma_nk | bigint (tự tăng) | PK |  | Mã dòng |
| ma_nd | int | FK | có | Người thực hiện (FK NGUOIDUNG) |
| thoigian | datetime |  |  | Thời điểm |
| hanhdong | nvarchar(40) |  |  | Thêm, Sửa, Xóa, Gửi đại đội, Duyệt, Không duyệt, Phát vé, Đăng nhập thất bại... |
| ten_bang | varchar(30) |  |  | Bảng tác động |
| ma_banghi | varchar(60) |  | có | Khóa bản ghi |
| giatri_cu | nvarchar(max) |  | có | JSON giá trị cũ |
| giatri_moi | nvarchar(max) |  | có | JSON giá trị mới; lý do (nếu có) nối sau " \| Lý do: " |
| ma_kiemtra | varbinary(32) |  |  | SHA-256(mã kiểm tra dòng trước + nội dung dòng) |
## 3. Những chỗ ERD chưa có và cách xử lý

ERD 18 bảng không giữ được một số quy tắc nghiệp vụ đã chốt. Nguyên tắc đã áp dụng: không thêm bảng; nếu buộc phải thêm thì thêm ít cột nhất và ghi rõ ở đây.

1. **NGUOIDUNG thêm cột.** ERD không có cột nhóm nên thêm `ma_nhom` (FK NHOMND). ASP.NET Core Identity (yêu cầu bắt buộc của đề) cần thêm 6 cột kỹ thuật: `tendangnhap_chuanhoa`, `tem_baomat`, `tem_dongbo`, `so_lan_sai`, `khoa_den`, `cho_phep_khoa`. Sơ đồ vẽ các cột này màu xám.
2. **Quy định không thành bảng.** Tỷ lệ vé theo năm học (năm 2: 30%, năm 3: 35%, năm 4 và 5: 40%), năm nhập học của đại đội, khung giờ ra vào (thứ Bảy 7:00 đến 21:00, Chủ nhật 7:00 đến 20:30, Đại đội 156 thứ Bảy về trước 20:30), tháng lên năm học (tháng 8) và các ngưỡng cảnh báo nằm trong `appsettings.json`, mục `QuyDinh`. Màn hình Danh mục, tab "Quy định" hiển thị các giá trị này. Ngưỡng cảnh báo và bật tắt sao lưu tự động sửa được trên màn hình, có hiệu lực tới khi khởi động lại; muốn giữ lâu dài thì sửa file cấu hình.
3. **Không có bảng phê duyệt.** Người ký lưu ở các cột ký của từng đơn (`ch_c`, `ch_pheduyet`, `ch_d`, `thutruong_hv`, `chihuy_d`, `thutruong_hocvien`), kết quả ở `trangthai_duyet`. Thời điểm duyệt và lý do không duyệt đọc từ NHATKYHD (dòng "Duyệt", "Không duyệt"; lý do nối sau " | Lý do: " trong `giatri_moi`).
4. **Không có danh mục loại vi phạm, danh sách đề nghị theo đợt và kết quả xử lý vi phạm.** VIPHAM lưu thẳng `ten_vipham` và `mucdo` (chương trình gợi ý sẵn 5 tên vi phạm thường gặp). Lớp lập đơn ở trạng thái nháp (`trangthai_duyet` = 0) rồi gửi tất cả cùng lúc lên đại đội.
5. **Xác nhận có mặt ở đại đội** là một dòng LUOTRAVAO với `huongdi` = 3 và `so_phutmuon`. Về muộn thì chương trình tự ghi VIPHAM "Về muộn" gắn với lượt đó.
6. **Tranh thủ miền Bắc hay miền Nam** suy ra từ tỉnh đứng đầu `diadiem_tt` (dạng "Tỉnh, địa chỉ chi tiết"); HOCVIEN không có cột quê quán.
7. **Thi ngoại ngữ:** tiểu đoàn lập công văn (THINGOAINGU) kèm danh sách học viên (CT_THINGOAINGU), trạng thái chờ Học viện; Học viện duyệt cả công văn. Học viên ra cổng bằng công văn, không dùng vé (LUOTRAVAO ghi `so_congvan` + `ma_hv` thay cho `ma_lancap`).
8. **HOCVIEN không có tình trạng**, nên quân số và định mức vé tính trên toàn bộ học viên của đơn vị. Học viên đã có đơn hoặc lượt ra vào thì không xóa được.
9. **LSDANGNHAP chỉ có 4 cột**, nên chỉ ghi phiên đăng nhập thành công; lần nhập sai mật khẩu ghi vào NHATKYHD ("Đăng nhập thất bại").

**Điểm cần nhóm quyết định:** cột `RANGOAI.ch_tieudoan` có trong ERD nhưng theo quy tắc đã chốt thì đơn ra ngoài chỉ duyệt đến đại đội, nên cột này hiện luôn để trống. Có thể giữ để dự phòng, hoặc xóa khỏi ERD cho gọn.

## 4. Mã số dùng trong các cột trạng thái

| Cột | Giá trị |
|---|---|
| trangthai_duyet | 0 nháp, 1 chờ đại đội, 2 chờ tiểu đoàn, 3 chờ Học viện, 4 đã duyệt, 5 không duyệt |
| RANGOAI.loai_rangoai | 1 ngày nghỉ, cuối tuần; 2 giờ nghỉ ngày hành chính |
| LUOTRAVAO.huongdi | 1 ra cổng, 2 vào cổng, 3 có mặt ở đại đội |
| GIAYRAVAO.trangthai_giay | 0 trong tủ, 1 đang cấp, 2 mất, 3 hủy |
| GIAYRAVAO.trangthai_tichke | 0 còn, 1 đang giữ ở cổng, 2 mất |
| VIPHAM.mucdo | 1 nhẹ, 2 trung bình, 3 nghiêm trọng |
| DONVI.cap_donvi | 1 lớp, 2 đại đội, 3 tiểu đoàn, 4 Học viện, 5 cơ quan |
| NGUOIDUNG.tinhtrang | 1 hoạt động, 0 khóa |
| NHOMND.ma_nhom | 1 quản trị, 2 lớp, 3 đại đội, 4 tiểu đoàn, 5 Học viện, 6 vệ binh |
| QUYEN.ma_quyen | "M01" đến "M15" quyền xem; thêm hậu tố "C" (ví dụ "M05C") là quyền cập nhật, xử lý |

Số cấp duyệt: ra ngoài đến đại đội; tranh thủ miền Bắc đến tiểu đoàn; tranh thủ miền Nam và thi ngoại ngữ đến Học viện. Trạng thái chi tiết của một đơn (đã phát vé, đang ở ngoài, quá giờ, hoàn thành) không lưu thành cột mà tính từ `trangthai_duyet`, CAPPHATGIAY và LUOTRAVAO.
