using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MTAAccess.Web.Data.Seed;
using MTAAccess.Web.Extensions;

namespace MTAAccess.Web.Data;

/// <summary>Tạo/cập nhật lược đồ CSDL và nạp dữ liệu giả lập lần đầu.</summary>
public static class KhoiTaoCsdl
{
    public static async Task ChayAsync(IServiceProvider root, ILogger log)
    {
        await using var scope = root.CreateAsyncScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var trangThai = sp.GetRequiredService<TrangThaiDuLieu>();
        var cauHinh = sp.GetRequiredService<IOptions<CauHinhHeThong>>().Value;

        if (trangThai.LaDemo)
        {
            // Chế độ Demo: SQLite cục bộ, tạo lược đồ trực tiếp từ mô hình EF.
            await db.Database.EnsureCreatedAsync();
            // Tệp Demo tạo từ phiên bản lược đồ cũ (trước ERD 18 bảng) thì tạo lại, vì EnsureCreated không sửa bảng đã có.
            var dungLuocDo = await db.Database.SqlQueryRaw<int>(
                "SELECT COUNT(*) AS Value FROM sqlite_master WHERE type = 'table' AND name IN ('CT_THINGOAINGU', 'CAPPHATGIAY', 'NGUOIDUNG')").SingleAsync();
            if (dungLuocDo != 3)
            {
                log.LogWarning("CSDL Demo thuộc lược đồ cũ, tạo lại theo ERD 18 bảng.");
                await db.Database.EnsureDeletedAsync();
                await db.Database.EnsureCreatedAsync();
            }
        }
        else
        {
            // SQL Server: áp dụng các Migration (Data/Migrations).
            await db.Database.MigrateAsync();
        }

        if (cauHinh.TuDongTaoDuLieuMau && !await db.DonVis.AnyAsync())
        {
            if (string.IsNullOrEmpty(cauHinh.MatKhauMau))
            {
                log.LogWarning("Chưa cấu hình HeThong:MatKhauMau: tài khoản mẫu được tạo nhưng chưa có mật khẩu đăng nhập.");
            }
            var now = sp.GetRequiredService<TimeProvider>().GetLocalNow().DateTime;
            await new DuLieuMauSeeder(db, sp.GetRequiredService<IPasswordHasher<NguoiDung>>(), sp.GetRequiredService<QuyDinh>()).TaoAsync(now, cauHinh.MatKhauMau);
            log.LogInformation("Đã tạo dữ liệu giả lập ({CheDo}).", trangThai.CheDo);
        }
    }
}
