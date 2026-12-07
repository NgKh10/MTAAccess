using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MTAAccess.Web.Data;

/// <summary>
/// Ngữ cảnh dữ liệu duy nhất của hệ thống. Kế thừa IdentityUserContext để bảng NGUOIDUNG
/// vừa là bảng NGUOIDUNG của ERD vừa là kho người dùng của ASP.NET Core Identity.
/// Phân quyền dùng bảng NHOMND, QUYEN, PHANQUYEN của đề tài nên không tạo bảng vai trò của Identity.
/// </summary>
public class ApplicationDbContext : IdentityUserContext<NguoiDung, int>
{
    private static readonly SemaphoreSlim KhoaChuoiBam = new(1, 1);

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<DonVi> DonVis => Set<DonVi>();
    public DbSet<CapBac> CapBacs => Set<CapBac>();
    public DbSet<ChucVu> ChucVus => Set<ChucVu>();
    public DbSet<HocVien> HocViens => Set<HocVien>();
    public DbSet<RaNgoai> RaNgoais => Set<RaNgoai>();
    public DbSet<TranhThu> TranhThus => Set<TranhThu>();
    public DbSet<ThiNgoaiNgu> ThiNgoaiNgus => Set<ThiNgoaiNgu>();
    public DbSet<CtThiNgoaiNgu> CtThiNgoaiNgus => Set<CtThiNgoaiNgu>();
    public DbSet<GiayRaVao> GiayRaVaos => Set<GiayRaVao>();
    public DbSet<CapPhatGiay> CapPhatGiays => Set<CapPhatGiay>();
    public DbSet<LuotRaVao> LuotRaVaos => Set<LuotRaVao>();
    public DbSet<ViPham> ViPhams => Set<ViPham>();
    public DbSet<NhomQuyen> NhomQuyens => Set<NhomQuyen>();
    public DbSet<Quyen> Quyens => Set<Quyen>();
    public DbSet<PhanQuyen> PhanQuyens => Set<PhanQuyen>();
    public DbSet<LichSuDangNhap> LichSuDangNhaps => Set<LichSuDangNhap>();
    public DbSet<NhatKy> NhatKys => Set<NhatKy>();
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();

    /// <summary>Bật khi phục hồi sao lưu: giữ nguyên mã băm đã có của các dòng nhật ký được chép lại.</summary>
    internal bool GiuNguyenMaBam { get; set; }

    /// <summary>Email, số điện thoại của IdentityUser được lớp cơ sở ánh xạ rồi bị bỏ qua có chủ đích (xem NguoiDungConfiguration).</summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.CoreEventId.MappedPropertyIgnoredWarning));

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        TenCotKieuGachDuoi.ApDung(builder);

        if (Database.IsSqlite())
        {
            // Chế độ Demo: bỏ kiểu cột riêng của SQL Server (nvarchar(max), datetime, tinyint...) để SQLite dùng kiểu mặc định;
            // kiểu theo từ điển dữ liệu vẫn được giữ nguyên trong Migration SQL Server.
            foreach (var p in builder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()))
            {
                p.SetColumnType(null);
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess) =>
        SaveChangesAsync(acceptAllChangesOnSuccess).GetAwaiter().GetResult();

    /// <summary>
    /// Trước khi ghi, tính mã băm nối tiếp cho các dòng nhật ký mới (ma_kiemtra = SHA-256 của mã băm dòng trước + nội dung dòng).
    /// Khóa tuần tự để hai yêu cầu đồng thời không tạo hai nhánh chuỗi băm.
    /// </summary>
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var moi = ChangeTracker.Entries<NhatKy>().Where(e => e.State == EntityState.Added).Select(e => e.Entity).ToList();
        if (moi.Count == 0 || GiuNguyenMaBam)
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        await KhoaChuoiBam.WaitAsync(cancellationToken);
        try
        {
            var truoc = await NhatKys.AsNoTracking().OrderByDescending(n => n.MaNk).Select(n => n.MaBamNoiTiep).FirstOrDefaultAsync(cancellationToken)
                        ?? Array.Empty<byte>();
            if (moi.Count == 1)
            {
                moi[0].MaBamNoiTiep = TinhMaBam(moi[0], truoc);
                return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            }
            // Nhiều dòng nhật ký trong một lần ghi: EF không bảo đảm thứ tự chèn (ma_nk) trùng thứ tự thêm,
            // nên ghi từng dòng một trong cùng giao dịch để chuỗi băm đúng thứ tự ma_nk.
            foreach (var dong in moi.Skip(1))
            {
                Entry(dong).State = EntityState.Detached;
            }
            var tx = Database.CurrentTransaction == null ? await Database.BeginTransactionAsync(cancellationToken) : null;
            try
            {
                moi[0].MaBamNoiTiep = TinhMaBam(moi[0], truoc);
                var n = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
                truoc = moi[0].MaBamNoiTiep;
                foreach (var dong in moi.Skip(1))
                {
                    dong.MaBamNoiTiep = TinhMaBam(dong, truoc);
                    NhatKys.Add(dong);
                    n += await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
                    truoc = dong.MaBamNoiTiep;
                }
                if (tx != null)
                {
                    await tx.CommitAsync(cancellationToken);
                }
                return n;
            }
            finally
            {
                if (tx != null)
                {
                    await tx.DisposeAsync();
                }
            }
        }
        finally
        {
            KhoaChuoiBam.Release();
        }
    }

    /// <summary>Mã băm của một dòng nhật ký, dùng chung cho lúc ghi và lúc kiểm tra toàn vẹn (M14).</summary>
    public static byte[] TinhMaBam(NhatKy d, byte[] maBamTruoc)
    {
        var noiDung = string.Join('|',
            Convert.ToHexString(maBamTruoc), d.MaNd?.ToString(), d.Tg.ToString("yyyy-MM-ddTHH:mm:ss"), d.HanhDong, d.BangTacDong,
            d.KhoaBanGhi, d.GiaTriCu, d.GiaTriMoi);
        return SHA256.HashData(Encoding.UTF8.GetBytes(noiDung));
    }
}
