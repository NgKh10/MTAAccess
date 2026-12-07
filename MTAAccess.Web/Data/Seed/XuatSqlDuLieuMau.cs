using MTAAccess.Web.Extensions;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;

namespace MTAAccess.Web.Data.Seed;

/// <summary>
/// Sinh script INSERT (cú pháp SQL Server) từ cùng bộ dữ liệu giả lập mà chế độ Demo dùng,
/// để nạp vào CSDL SQL Server đã tạo bằng Migration hoặc script Database/Schema.
/// Chạy: dotnet run --project MTAAccess.Web -- --xuat-sql-du-lieu-mau Database/SeedData/02_du_lieu_mau.sql
/// </summary>
public static class XuatSqlDuLieuMau
{
    private static readonly (Type Kieu, bool CoIdentity)[] ThuTu =
    [
        (typeof(CapBac), false), (typeof(ChucVu), false), (typeof(NhomQuyen), false), (typeof(Quyen), false), (typeof(PhanQuyen), false),
        (typeof(DonVi), false), (typeof(HocVien), false), (typeof(NguoiDung), true), (typeof(LichSuDangNhap), true),
        (typeof(ThiNgoaiNgu), false), (typeof(CtThiNgoaiNgu), false), (typeof(RaNgoai), true), (typeof(TranhThu), false),
        (typeof(GiayRaVao), false), (typeof(CapPhatGiay), true), (typeof(LuotRaVao), true), (typeof(ViPham), true), (typeof(NhatKy), true)
    ];

    public static async Task XuatAsync(string duongDan, string matKhauMau, QuyDinh quyDinh)
    {
        await using var cn = new SqliteConnection("Data Source=:memory:");
        await cn.OpenAsync();
        var opt = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(cn).Options;
        await using var db = new ApplicationDbContext(opt);
        await db.Database.EnsureCreatedAsync();
        await new DuLieuMauSeeder(db, new PasswordHasher<NguoiDung>(), quyDinh).TaoAsync(DateTime.Now, matKhauMau);
        db.ChangeTracker.Clear();

        var sb = new StringBuilder();
        sb.AppendLine("-- Dữ liệu GIẢ LẬP phục vụ chạy thử MTA Access. Không chứa thông tin nhân sự thật.");
        sb.AppendLine($"-- Sinh tự động ngày {DateTime.Now:dd/MM/yyyy HH:mm} bởi MTAAccess.Web --xuat-sql-du-lieu-mau.");
        sb.AppendLine("-- Chạy sau khi đã tạo lược đồ (Database/Schema/01_tao_bang.sql hoặc dotnet ef database update).");
        sb.AppendLine("SET NOCOUNT ON;");
        sb.AppendLine("SET XACT_ABORT ON;");
        sb.AppendLine("BEGIN TRANSACTION;");
        sb.AppendLine();

        foreach (var (kieu, coIdentity) in ThuTu)
        {
            var et = db.Model.FindEntityType(kieu)!;
            var bang = et.GetTableName()!;
            var cot = et.GetProperties().Where(p => p.GetColumnName() is not null).ToList();
            var tapHop = (IQueryable<object>)typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!.MakeGenericMethod(kieu).Invoke(db, null)!;
            var dong = await tapHop.AsNoTracking().ToListAsync();
            if (kieu == typeof(DonVi))
            {
                // Đơn vị cha trước đơn vị con: Học viện, cơ quan trực thuộc, tiểu đoàn, đại đội, lớp.
                dong = dong.Cast<DonVi>().OrderBy(d => d.CapDv switch { CapDonVi.HocVien => 0, CapDonVi.CoQuan => 1, CapDonVi.TieuDoan => 2, CapDonVi.DaiDoi => 3, _ => 4 })
                    .Cast<object>().ToList();
            }
            sb.AppendLine($"-- {bang}: {dong.Count} dòng");
            if (dong.Count == 0)
            {
                continue;
            }
            if (coIdentity)
            {
                sb.AppendLine($"SET IDENTITY_INSERT [{bang}] ON;");
            }
            var dsCot = string.Join(", ", cot.Select(c => $"[{c.GetColumnName()}]"));
            foreach (var o in dong)
            {
                var giaTri = cot.Select(c =>
                {
                    var v = c.GetGetter().GetClrValue(o);
                    var conv = c.GetValueConverter() ?? c.GetTypeMapping().Converter;
                    if (v != null && conv != null)
                    {
                        v = conv.ConvertToProvider(v);
                    }
                    return Sql(v);
                });
                sb.AppendLine($"INSERT INTO [{bang}] ({dsCot}) VALUES ({string.Join(", ", giaTri)});");
            }
            if (coIdentity)
            {
                sb.AppendLine($"SET IDENTITY_INSERT [{bang}] OFF;");
            }
            sb.AppendLine();
        }
        sb.AppendLine("COMMIT TRANSACTION;");
        var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
        if (!string.IsNullOrEmpty(thuMuc))
        {
            Directory.CreateDirectory(thuMuc);
        }
        await File.WriteAllTextAsync(duongDan, sb.ToString(), new UTF8Encoding(true));
    }

    internal static string Sql(object? v) => v switch
    {
        null => "NULL",
        string s => "N'" + s.Replace("'", "''") + "'",
        bool b => b ? "1" : "0",
        DateTime d => $"'{d:yyyy-MM-ddTHH:mm:ss}'",
        DateTimeOffset d => $"'{d:yyyy-MM-ddTHH:mm:sszzz}'",
        DateOnly d => $"'{d:yyyy-MM-dd}'",
        TimeOnly t => $"'{t:HH\\:mm\\:ss}'",
        TimeSpan t => $"'{t:hh\\:mm\\:ss}'",
        byte[] b => "0x" + Convert.ToHexString(b),
        Enum e => Convert.ToInt64(e, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => "N'" + v.ToString()!.Replace("'", "''") + "'"
    };
}
