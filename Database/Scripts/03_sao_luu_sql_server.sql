/*
  MTA Access - Sao lưu và phục hồi ở mức SQL Server (bổ sung cho chức năng M15 trong ứng dụng).
  M15 trong ứng dụng sao lưu dữ liệu nghiệp vụ ra tệp JSON có mã băm SHA-256 (dùng được cả ở chế độ Demo).
  Script này dành cho quản trị CSDL khi triển khai trên SQL Server. Đổi đường dẫn cho phù hợp máy chủ.
*/
DECLARE @tep nvarchar(400) = N'C:\SaoLuu\MTAAccess_' + FORMAT(SYSDATETIME(), 'yyyyMMdd_HHmmss') + N'.bak';

BACKUP DATABASE [MTAAccess]
    TO DISK = @tep
    WITH INIT, CHECKSUM, COMPRESSION, NAME = N'MTA Access - sao lưu toàn bộ';

RESTORE VERIFYONLY FROM DISK = @tep WITH CHECKSUM;
GO

/* Phục hồi (chạy thủ công, đã dừng ứng dụng):
USE master;
ALTER DATABASE [MTAAccess] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [MTAAccess] FROM DISK = N'C:\SaoLuu\MTAAccess_yyyyMMdd_HHmmss.bak' WITH REPLACE, CHECKSUM;
ALTER DATABASE [MTAAccess] SET MULTI_USER;
*/
