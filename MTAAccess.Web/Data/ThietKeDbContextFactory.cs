using Microsoft.EntityFrameworkCore.Design;

namespace MTAAccess.Web.Data;

/// <summary>
/// Dùng khi chạy lệnh "dotnet ef migrations ..." để Migration luôn sinh cho SQL Server
/// (không phụ thuộc chế độ Demo/SQLite lúc chạy). Chuỗi kết nối lấy từ biến môi trường
/// MTA_SQLSERVER nếu có, mặc định LocalDB, không chứa mật khẩu.
/// </summary>
public sealed class ThietKeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var chuoi = Environment.GetEnvironmentVariable("MTA_SQLSERVER")
                    ?? "Server=(localdb)\\MSSQLLocalDB;Database=MTAAccess;Trusted_Connection=True;TrustServerCertificate=True";
        var opt = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(chuoi).Options;
        return new ApplicationDbContext(opt);
    }
}
