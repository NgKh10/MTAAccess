/*
  MTA Access - Tạo cơ sở dữ liệu trên SQL Server (2019 trở lên hoặc LocalDB).
  Chạy bằng SSMS/Azure Data Studio/sqlcmd với tài khoản có quyền dbcreator.
  Script KHÔNG tạo tài khoản đăng nhập SQL và không chứa mật khẩu: dùng Windows Authentication
  hoặc tạo login riêng theo quy định của máy triển khai.

  Thứ tự chạy:
    1. Database/Scripts/00_tao_csdl.sql      (tệp này)
    2. Database/Schema/01_tao_bang.sql       (tạo bảng, khóa, ràng buộc - sinh từ migration EF Core)
    3. Database/SeedData/02_du_lieu_mau.sql  (dữ liệu giả lập, chỉ dùng cho demo)
  Hoặc bỏ qua bước 2, 3: chạy ứng dụng ở chế độ SqlServer, ứng dụng tự áp dụng migration và nạp dữ liệu mẫu.
*/
IF DB_ID(N'MTAAccess') IS NULL
BEGIN
    CREATE DATABASE [MTAAccess] COLLATE Vietnamese_CI_AS;
END
GO

ALTER DATABASE [MTAAccess] SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
GO
