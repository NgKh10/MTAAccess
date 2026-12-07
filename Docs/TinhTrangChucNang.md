# Tình trạng chức năng

Đánh giá tại thời điểm bàn giao (07/12/2026, sau khi chuyển CSDL sang ERD phiên bản 2), dựa trên chạy thử thực tế và bộ kiểm thử tự động (xem `BaoCaoKiemThu.md`).

## Đã hoàn thành

| Mô đun | Chức năng |
|---|---|
| Đăng nhập | Đăng nhập bằng Identity, khóa 15 phút sau 5 lần sai, đổi mật khẩu, đăng xuất (POST), trang từ chối truy cập, hết phiên sau 30 phút không thao tác |
| Trang làm việc | Số liệu tổng hợp theo vai trò, việc cần xử lý, tra cứu nhanh học viên trên thanh tiêu đề |
| M01 | Tài khoản theo đơn vị (mỗi đơn vị một tài khoản dùng chung, bảng NGUOIDUNG): danh sách kèm lần đăng nhập gần nhất, thêm, sửa, đặt lại mật khẩu, khóa/mở khóa; phân quyền nhóm × chức năng (Không/Xem/Cập nhật, lưu thành quyền "Mxx" và "MxxC" trong PHANQUYEN) |
| M02 | Đơn vị (cây Học viện → tiểu đoàn → đại đội → lớp, cơ quan trực thuộc); cấp bậc; chức vụ; tab Quy định hiển thị tỷ lệ vé theo năm học, năm nhập học, khung giờ (đọc từ `appsettings.json`, mục `QuyDinh`, vì ERD không có bảng cho các quy định này) |
| M03 | Học viên: tìm kiếm, lọc theo đơn vị, phân trang, thêm, sửa, xóa có kiểm tra ràng buộc (học viên đã có đơn hoặc lượt ra vào không xóa được) |
| M04 | Lớp thêm/sửa/xóa đơn nháp (ra ngoài, tranh thủ có chọn tỉnh từ API hoặc danh sách 34 tỉnh dự phòng), gợi ý theo lịch sử, chặn vượt chỉ tiêu vé của lớp theo ngày và ngoài khung giờ; cảnh báo (trùng thời gian, quá số lần/tháng, vi phạm gần đây) cần xác nhận; gửi tất cả đơn nháp lên đại đội |
| M05 | Xét duyệt cấp đại đội: đề xuất của hệ thống, duyệt/không duyệt nhiều đăng ký, màn hình xác nhận khi duyệt trái đề xuất, bắt buộc lý do khi không duyệt, bắt buộc ghi người ký, chỉ tiêu vé từng lớp theo ngày, in danh sách |
| M06 | Tổng hợp của tiểu đoàn theo loại (tranh thủ, ngoại ngữ, đã duyệt) kèm định mức vé từng đại đội, lập công văn thi ngoại ngữ kèm danh sách học viên và in công văn, in danh sách, in đơn thi ngoại ngữ |
| M07 | Phê duyệt cấp tiểu đoàn và Học viện (ghi người ký vào cột ký của đơn); Học viện duyệt công văn thi ngoại ngữ cho cả danh sách |
| M08 | Phát vé từ tủ vé (tranh thủ kèm giấy nghỉ phép đã đánh số khi lập đơn), xác nhận có mặt (ghi lượt có mặt kèm số phút muộn, thu vé về tủ, tự ghi vi phạm về muộn), thu vé khi không ra, báo mất, tìm thấy vé, tủ vé so với định mức, bổ sung vé theo định mức, in giấy nghỉ phép |
| M09 | Tra số vé, số giấy nghỉ phép hoặc mã học viên (thi ngoại ngữ đi bằng công văn) tại cổng, kiểm tra hiệu lực và đúng ngày (không kiểm soát giờ), ghi lượt ra/vào, cập nhật tích kê, lập vi phạm khi không đạt yêu cầu giấy tờ, lễ tiết, tác phong |
| M10 | Lịch sử ra vào: lọc, phân trang, xuất CSV; tra cứu học viên; hồ sơ ra vào của học viên |
| M11 | Vi phạm và sai lệch: danh sách lọc theo tên vi phạm, mức độ; ghi vi phạm (tên gợi ý sẵn, mức độ); sai lệch giữa đăng ký và thực tế |
| M12 | Thống kê theo đơn vị, loại ra ngoài, vé so với định mức, vi phạm; chọn nhanh 7 ngày/30 ngày/tháng; in; xuất CSV (UTF-8 BOM, chống chèn công thức) |
| M13 | Hỗ trợ ra quyết định: đối chiếu kế hoạch và thực tế 4 tuần gần nhất, cảnh báo (quá giờ, vượt chỉ tiêu ngày mai, thiếu vé so với định mức, vi phạm lặp lại), ngưỡng quy tắc (sửa được theo quyền, có hiệu lực tới khi khởi động lại; giá trị lâu dài ở `QuyDinh:ThamSo`), đề xuất cho các đơn đang chờ xét duyệt |
| M14 | Nhật ký hoạt động có lọc theo tài khoản, hành động, bảng; xem chi tiết giá trị cũ/mới và lý do; kiểm tra toàn vẹn chuỗi băm; lịch sử đăng nhập (giờ đăng nhập, đăng xuất); lần nhập sai mật khẩu ghi trong nhật ký hoạt động |
| M15 | Sao lưu thủ công/tự động (giới hạn 20 bản), tải về, xuất dữ liệu hiện tại, phục hồi từ bản lưu hoặc tệp tải lên (kiểm tra mã băm), khôi phục dữ liệu mẫu; bắt buộc lý do; tự sao lưu trước khi phục hồi |
| Chung | Chế độ Demo không cần SQL Server; tự chuyển Demo khi không kết nối được SQL Server; trang lỗi thân thiện; bản in; giao diện giữ theo HTML gốc |

## Hoàn thành một phần / chưa kiểm chứng đầy đủ

| Nội dung | Tình trạng |
|---|---|
| Chế độ SQL Server | Migration `KhoiTao` và script `01_tao_bang.sql` được sinh bằng EF Core cho SQL Server; mã nguồn có nhánh `SET IDENTITY_INSERT` cho phục hồi. **Chưa chạy thử trên SQL Server thật** vì môi trường phát triển (Linux, không có SQL Server). Toàn bộ kiểm thử chạy trên SQLite (chế độ Demo). Cần chạy thử trên máy có LocalDB/SQL Server trước khi trình bày |
| Visual Studio trên Windows | Đã cấu hình `launchSettings.json`, `.vscode/launch.json`, `tasks.json`; chưa mở thử bằng Visual Studio trên Windows |
| HTTPS | Có cấu hình `BatBuocHttps` (HSTS, chuyển hướng) và profile `Demo (https)`; chưa thử với chứng chỉ triển khai thật |
| Kiểm thử giao diện phía trình duyệt | Kiểm thử tự động kiểm tra HTML trả về từ máy chủ; chưa có kiểm thử JavaScript tự động (Selenium/Playwright). Các hành vi JS (xác nhận, chọn tất cả, gợi ý) đã thử thủ công |
| Khóa bảo vệ dữ liệu | Lưu tại `App_Data/Keys` dạng chưa mã hóa (phù hợp demo). Triển khai thật nên mã hóa khóa (DPAPI/chứng chỉ) |

## Chưa thực hiện (ngoài phạm vi)

- Đăng nhập một lần, xác thực hai lớp, gửi thư điện tử/tin nhắn.
- Kết nối hệ thống nghiệp vụ, mạng thật của Học viện (yêu cầu đề bài không cho phép).
- Đánh giá an toàn thông tin chính thức. Hệ thống **không** được tuyên bố đạt tiêu chuẩn bảo mật quân sự.
