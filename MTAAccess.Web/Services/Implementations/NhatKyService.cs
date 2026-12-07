using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class NhatKyService : INhatKyService
{
    internal static readonly JsonSerializerOptions Json = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        TypeInfoResolver = BoQuaDieuHuong.Resolver
    };

    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly TimeProvider _clock;

    public NhatKyService(ApplicationDbContext db, INguoiDungHienTai user, TimeProvider clock)
    {
        _db = db;
        _user = user;
        _clock = clock;
    }

    public void Ghi(string hanhDong, string bang, object? khoa, object? giaTriCu = null, object? giaTriMoi = null, string? lyDo = null, int? maTk = null)
    {
        var now = _clock.GetLocalNow().DateTime;
        _db.NhatKys.Add(new NhatKy
        {
            MaNd = maTk ?? (_user.MaNd == 0 ? null : _user.MaNd),
            Tg = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second),
            HanhDong = Cat(hanhDong, 40)!,
            BangTacDong = Cat(bang, 30)!,
            KhoaBanGhi = Cat(Convert.ToString(khoa, System.Globalization.CultureInfo.InvariantCulture), 60),
            GiaTriCu = GiaTri(giaTriCu),
            // NHATKYHD không có cột lý do: lý do (nếu có) ghi nối sau giá trị mới.
            GiaTriMoi = string.IsNullOrWhiteSpace(lyDo) ? GiaTri(giaTriMoi) : GiaTri(giaTriMoi) + DauLyDo + Cat(lyDo.Trim(), 300)
        });
    }

    /// <summary>Dấu phân cách lý do trong giatri_moi.</summary>
    public const string DauLyDo = " | Lý do: ";

    /// <summary>Tách lý do đã ghi kèm trong giatri_moi.</summary>
    public static string? LyDoCua(string? giaTriMoi)
    {
        if (giaTriMoi == null)
        {
            return null;
        }
        var i = giaTriMoi.LastIndexOf(DauLyDo, StringComparison.Ordinal);
        return i < 0 ? null : giaTriMoi[(i + DauLyDo.Length)..];
    }

    public async Task GhiNgayAsync(string hanhDong, string bang, object? khoa, object? giaTriCu = null, object? giaTriMoi = null, string? lyDo = null, int? maTk = null)
    {
        Ghi(hanhDong, bang, khoa, giaTriCu, giaTriMoi, lyDo, maTk);
        await _db.SaveChangesAsync();
    }

    private static string? Cat(string? s, int n) => string.IsNullOrEmpty(s) ? s : s.Length > n ? s[..n] : s;

    private static string? GiaTri(object? v) => v switch
    {
        null => null,
        string s => s,
        _ => JsonSerializer.Serialize(v, Json)
    };

    public async Task<NhatKyIndexViewModel> DanhSachAsync(NhatKyLocViewModel loc)
    {
        var tu = (loc.TuNgay ?? DateOnly.FromDateTime(_clock.GetLocalNow().DateTime.AddDays(-7))).ToDateTime(TimeOnly.MinValue);
        loc.TuNgay = DateOnly.FromDateTime(tu);
        var cacTk = await _db.NguoiDungs.AsNoTracking().OrderBy(t => t.UserName)
            .Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(t.UserName, t.Id.ToString(), t.Id == loc.NguoiDung)).ToListAsync();
        if (loc.Tab == "dn")
        {
            // Lịch sử đăng nhập (LSDANGNHAP).
            var qd = _db.LichSuDangNhaps.AsNoTracking().Include(l => l.NguoiDung).Where(l => l.TgDangNhap >= tu);
            if (loc.NguoiDung != null)
            {
                qd = qd.Where(l => l.MaNd == loc.NguoiDung);
            }
            var tongDn = await qd.CountAsync();
            var soTrangDn = Math.Max(1, (int)Math.Ceiling(tongDn / 50.0));
            var trangDn = Math.Clamp(loc.Trang, 1, soTrangDn);
            var mucDn = await qd.OrderByDescending(l => l.MaLsdn).Skip((trangDn - 1) * 50).Take(50).ToListAsync();
            return new NhatKyIndexViewModel
            {
                Loc = loc,
                Trang = new TrangDuLieu<NhatKy>(Array.Empty<NhatKy>(), 1, 50, 0),
                DangNhap = new TrangDuLieu<LichSuDangNhap>(mucDn, trangDn, 50, tongDn),
                TongSoDong = await _db.LichSuDangNhaps.CountAsync(),
                CacTaiKhoan = cacTk
            };
        }
        var q = _db.NhatKys.AsNoTracking().Include(n => n.NguoiDung).Where(n => n.Tg >= tu);
        if (loc.NguoiDung != null)
        {
            q = q.Where(n => n.MaNd == loc.NguoiDung);
        }
        if (!string.IsNullOrEmpty(loc.HanhDong))
        {
            q = q.Where(n => n.HanhDong == loc.HanhDong);
        }
        if (!string.IsNullOrEmpty(loc.Bang))
        {
            q = q.Where(n => n.BangTacDong == loc.Bang);
        }
        var tong = await q.CountAsync();
        var coTrang = 50;
        var soTrang = Math.Max(1, (int)Math.Ceiling(tong / (double)coTrang));
        var trang = Math.Clamp(loc.Trang, 1, soTrang);
        var muc = await q.OrderByDescending(n => n.MaNk).Skip((trang - 1) * coTrang).Take(coTrang).ToListAsync();
        return new NhatKyIndexViewModel
        {
            Loc = loc,
            Trang = new TrangDuLieu<NhatKy>(muc, trang, coTrang, tong),
            TongSoDong = await _db.NhatKys.CountAsync(),
            CacTaiKhoan = cacTk,
            CacHanhDong = await _db.NhatKys.Select(n => n.HanhDong).Distinct().OrderBy(x => x).ToListAsync(),
            CacBang = await _db.NhatKys.Select(n => n.BangTacDong).Distinct().OrderBy(x => x).ToListAsync()
        };
    }

    public Task<NhatKy?> ChiTietAsync(long maNk) => _db.NhatKys.AsNoTracking().Include(n => n.NguoiDung).FirstOrDefaultAsync(n => n.MaNk == maNk);

    public async Task<(int SoDong, long? DongLoi)> KiemTraToanVenAsync()
    {
        var truoc = Array.Empty<byte>();
        var dem = 0;
        long? loi = null;
        await foreach (var d in _db.NhatKys.AsNoTracking().OrderBy(n => n.MaNk).AsAsyncEnumerable())
        {
            dem++;
            if (!ApplicationDbContext.TinhMaBam(d, truoc).AsSpan().SequenceEqual(d.MaBamNoiTiep))
            {
                loi = d.MaNk;
                break;
            }
            truoc = d.MaBamNoiTiep;
        }
        Ghi("Kiểm tra toàn vẹn nhật ký", "NHATKYHD", null, null, new { ket_qua = loi == null ? "Hợp lệ" : "Lỗi tại " + loi });
        await _db.SaveChangesAsync();
        return (dem, loi);
    }
}
