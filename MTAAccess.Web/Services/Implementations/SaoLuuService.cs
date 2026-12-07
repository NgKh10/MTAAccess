using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MTAAccess.Web.Data.Seed;
using MTAAccess.Web.Extensions;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// Sao lưu toàn bộ các bảng ra tệp JSON (kèm mã băm SHA-256 để phát hiện tệp bị sửa) và phục hồi trong một giao dịch.
/// Cách làm này dùng được cho cả chế độ Demo (SQLite) và SQL Server; với SQL Server có thể dùng thêm BACKUP DATABASE
/// (xem Database/Scripts/03_sao_luu_sql_server.sql).
/// </summary>
public sealed class SaoLuuService : ISaoLuuService
{
    private const int PhienBan = 3;
    private static readonly JsonSerializerOptions Json = new()
    {
        TypeInfoResolver = BoQuaDieuHuong.ResolverSaoLuu,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };
    private static readonly SemaphoreSlim Khoa = new(1, 1);
    private static readonly HashSet<string> BangHopLe = new(StringComparer.Ordinal)
    {
        "CAPBAC", "CHUCVU", "NHOMND", "QUYEN", "PHANQUYEN", "DONVI", "HOCVIEN", "NGUOIDUNG", "LSDANGNHAP", "THINGOAINGU", "CT_THINGOAINGU",
        "RANGOAI", "TRANHTHU", "GIAYRAVAO", "CAPPHATGIAY", "LUOTRAVAO", "VIPHAM", "NHATKYHD"
    };

    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly INhatKyService _nhatKy;
    private readonly IPhanQuyenService _quyen;
    private readonly IPhamViService _phamVi;
    private readonly IPasswordHasher<NguoiDung> _hasher;
    private readonly TimeProvider _clock;
    private readonly CauHinhHeThong _cauHinh;
    private readonly string _thuMuc;
    private readonly QuyDinh _quyDinh;

    public SaoLuuService(ApplicationDbContext db, INguoiDungHienTai user, INhatKyService nhatKy, IPhanQuyenService quyen, IPhamViService phamVi,
        IPasswordHasher<NguoiDung> hasher, TimeProvider clock, IOptions<CauHinhHeThong> cauHinh, IWebHostEnvironment env, QuyDinh quyDinh)
    {
        _quyDinh = quyDinh;
        _db = db;
        _user = user;
        _nhatKy = nhatKy;
        _quyen = quyen;
        _phamVi = phamVi;
        _hasher = hasher;
        _clock = clock;
        _cauHinh = cauHinh.Value;
        _thuMuc = Path.IsPathRooted(_cauHinh.ThuMucSaoLuu) ? _cauHinh.ThuMucSaoLuu : Path.Combine(env.ContentRootPath, _cauHinh.ThuMucSaoLuu);
    }

    private DateTime Now => _clock.GetLocalNow().DateTime;

    /// <summary>Nội dung một tệp sao lưu.</summary>
    private sealed class TepSaoLuu
    {
        public int PhienBan { get; set; }
        public int So { get; set; }
        public DateTime Tg { get; set; }
        public string NguoiThucHien { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
        public bool TuDong { get; set; }
        public string MaBam { get; set; } = string.Empty;
        public string DuLieu { get; set; } = string.Empty;
    }

    /// <summary>Toàn bộ dữ liệu của các bảng.</summary>
    private sealed class DuLieu
    {
        public List<DonVi> DonVi { get; set; } = new();
        public List<CapBac> CapBac { get; set; } = new();
        public List<ChucVu> ChucVu { get; set; } = new();
        public List<NhomQuyen> NhomQuyen { get; set; } = new();
        public List<Quyen> Quyen { get; set; } = new();
        public List<PhanQuyen> PhanQuyen { get; set; } = new();
        public List<HocVien> HocVien { get; set; } = new();
        public List<NguoiDung> NguoiDung { get; set; } = new();
        public List<LichSuDangNhap> LichSuDangNhap { get; set; } = new();
        public List<ThiNgoaiNgu> ThiNgoaiNgu { get; set; } = new();
        public List<CtThiNgoaiNgu> CtThiNgoaiNgu { get; set; } = new();
        public List<RaNgoai> RaNgoai { get; set; } = new();
        public List<TranhThu> TranhThu { get; set; } = new();
        public List<GiayRaVao> GiayRaVao { get; set; } = new();
        public List<CapPhatGiay> CapPhatGiay { get; set; } = new();
        public List<LuotRaVao> LuotRaVao { get; set; } = new();
        public List<ViPham> ViPham { get; set; } = new();
        public List<NhatKy> NhatKy { get; set; } = new();
    }

    private static string Bam(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    private IEnumerable<(string Tep, TepSaoLuu? Noi)> DocTatCa()
    {
        if (!Directory.Exists(_thuMuc))
        {
            yield break;
        }
        foreach (var f in Directory.GetFiles(_thuMuc, "saoluu_*.json"))
        {
            TepSaoLuu? t = null;
            try
            {
                t = JsonSerializer.Deserialize<TepSaoLuu>(File.ReadAllText(f, Encoding.UTF8));
            }
            catch (JsonException)
            {
            }
            yield return (f, t);
        }
    }

    public IReadOnlyList<BanSaoLuu> DanhSach() => DocTatCa()
        .Where(x => x.Noi != null)
        .Select(x => new BanSaoLuu(x.Noi!.So, x.Noi.Tg, x.Noi.NguoiThucHien, x.Noi.GhiChu, x.Noi.TuDong, new FileInfo(x.Tep).Length, x.Noi.MaBam,
            Bam(x.Noi.DuLieu) == x.Noi.MaBam, Path.GetFileName(x.Tep)))
        .OrderByDescending(b => b.So).ToList();

    private bool TuDongBat => !_quyDinh.ThamSo.TryGetValue(MaThamSo.TuDongSaoLuu, out var v) || v == 1;

    public Task<SaoLuuIndexViewModel> TrangAsync() => Task.FromResult(new SaoLuuIndexViewModel
    {
        BanSaoLuu = DanhSach(),
        TuDongSaoLuu = TuDongBat,
        SoBanToiDa = _cauHinh.SoBanSaoLuuToiDa,
        CheDoDuLieu = _cauHinh.CheDoDuLieu
    });

    private async Task<string> XuatDuLieuAsync()
    {
        var d = new DuLieu
        {
            DonVi = await _db.DonVis.AsNoTracking().ToListAsync(),
            CapBac = await _db.CapBacs.AsNoTracking().ToListAsync(),
            ChucVu = await _db.ChucVus.AsNoTracking().ToListAsync(),
            NhomQuyen = await _db.NhomQuyens.AsNoTracking().ToListAsync(),
            Quyen = await _db.Quyens.AsNoTracking().ToListAsync(),
            PhanQuyen = await _db.PhanQuyens.AsNoTracking().ToListAsync(),
            HocVien = await _db.HocViens.AsNoTracking().ToListAsync(),
            NguoiDung = await _db.NguoiDungs.AsNoTracking().ToListAsync(),
            LichSuDangNhap = await _db.LichSuDangNhaps.AsNoTracking().ToListAsync(),
            ThiNgoaiNgu = await _db.ThiNgoaiNgus.AsNoTracking().ToListAsync(),
            CtThiNgoaiNgu = await _db.CtThiNgoaiNgus.AsNoTracking().ToListAsync(),
            RaNgoai = await _db.RaNgoais.AsNoTracking().ToListAsync(),
            TranhThu = await _db.TranhThus.AsNoTracking().ToListAsync(),
            GiayRaVao = await _db.GiayRaVaos.AsNoTracking().ToListAsync(),
            CapPhatGiay = await _db.CapPhatGiays.AsNoTracking().ToListAsync(),
            LuotRaVao = await _db.LuotRaVaos.AsNoTracking().ToListAsync(),
            ViPham = await _db.ViPhams.AsNoTracking().ToListAsync(),
            NhatKy = await _db.NhatKys.AsNoTracking().OrderBy(n => n.MaNk).ToListAsync()
        };
        return JsonSerializer.Serialize(d, Json);
    }

    public async Task<KetQua<BanSaoLuu>> TaoAsync(string? ghiChu, bool tuDong = false)
    {
        await Khoa.WaitAsync();
        try
        {
            Directory.CreateDirectory(_thuMuc);
            var duLieu = await XuatDuLieuAsync();
            var so = DocTatCa().Where(x => x.Noi != null).Select(x => x.Noi!.So).DefaultIfEmpty(0).Max() + 1;
            var tep = new TepSaoLuu
            {
                PhienBan = PhienBan, So = so, Tg = Now, NguoiThucHien = _user.DaDangNhap ? _user.TenDangNhap : "he_thong",
                GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? "Sao lưu thủ công" : ghiChu.Trim(), TuDong = tuDong, MaBam = Bam(duLieu), DuLieu = duLieu
            };
            var ten = $"saoluu_{so:0000}_{tep.Tg:yyyyMMdd_HHmmss}.json";
            await File.WriteAllTextAsync(Path.Combine(_thuMuc, ten), JsonSerializer.Serialize(tep), Encoding.UTF8);
            foreach (var cu in DanhSach().Skip(Math.Max(1, _cauHinh.SoBanSaoLuuToiDa)))
            {
                File.Delete(Path.Combine(_thuMuc, cu.TenTep));
            }
            await _nhatKy.GhiNgayAsync(tuDong ? "Sao lưu tự động" : "Sao lưu", "SAOLUU", so, null, new { tg = tep.Tg, kich_thuoc = duLieu.Length, ma_bam = tep.MaBam });
            var bk = new BanSaoLuu(so, tep.Tg, tep.NguoiThucHien, tep.GhiChu, tuDong, duLieu.Length, tep.MaBam, true, ten);
            return KetQua<BanSaoLuu>.Ok(bk, $"Đã tạo bản sao lưu số {so}.");
        }
        finally
        {
            Khoa.Release();
        }
    }

    public async Task TuDongSaoLuuNeuCanAsync()
    {
        var bat = TuDongBat;
        if (bat && !DanhSach().Any(b => b.Tg.Date == Now.Date))
        {
            await TaoAsync("Sao lưu tự động hằng ngày", tuDong: true);
        }
    }

    public async Task<KetQua> DatTuDongAsync(bool bat)
    {
        // ERD không có bảng tham số: thiết lập nằm ở appsettings.json (QuyDinh:ThamSo:tu_dong_sao_luu).
        // Thay đổi ở đây có hiệu lực tới khi khởi động lại chương trình.
        var cu = TuDongBat ? 1 : 0;
        _quyDinh.ThamSo[MaThamSo.TuDongSaoLuu] = bat ? 1 : 0;
        await _nhatKy.GhiNgayAsync("Sửa", "QUYDINH", MaThamSo.TuDongSaoLuu, cu, bat ? 1 : 0);
        return KetQua.Ok((bat ? "Đã bật tự động sao lưu hằng ngày." : "Đã tắt tự động sao lưu.")
            + " Muốn giữ sau khi khởi động lại, sửa QuyDinh:ThamSo:tu_dong_sao_luu trong appsettings.json.");
    }

    private string? DuongDan(int so)
    {
        var b = DanhSach().FirstOrDefault(x => x.So == so);
        return b == null ? null : Path.Combine(_thuMuc, b.TenTep);
    }

    public (byte[] Noi, string TenTep)? TaiVe(int so)
    {
        var p = DuongDan(so);
        return p == null ? null : (File.ReadAllBytes(p), Path.GetFileName(p));
    }

    public async Task<(byte[] Noi, string TenTep)> XuatHienTaiAsync()
    {
        var duLieu = await XuatDuLieuAsync();
        var tep = new TepSaoLuu
        {
            PhienBan = PhienBan, So = 0, Tg = Now, NguoiThucHien = _user.TenDangNhap, GhiChu = "Tải bản hiện tại về máy", MaBam = Bam(duLieu), DuLieu = duLieu
        };
        await _nhatKy.GhiNgayAsync("Sao lưu ra tệp", "SAOLUU", null, null, new { kich_thuoc = duLieu.Length });
        return (Encoding.UTF8.GetBytes(JsonSerializer.Serialize(tep)), $"mta_access_{tep.Tg:yyyyMMdd_HHmm}.json");
    }

    public async Task<KetQua> XoaAsync(int so)
    {
        var p = DuongDan(so);
        if (p == null)
        {
            return KetQua.Fail("Không tìm thấy bản sao lưu.");
        }
        File.Delete(p);
        await _nhatKy.GhiNgayAsync("Xóa", "SAOLUU", so);
        return KetQua.Ok($"Đã xóa bản sao lưu số {so}.");
    }

    public async Task<KetQua> PhucHoiAsync(int so, string lyDo)
    {
        var p = DuongDan(so);
        if (p == null)
        {
            return KetQua.Fail("Không tìm thấy bản sao lưu.");
        }
        await using var fs = File.OpenRead(p);
        return await PhucHoiTuTepAsync(fs, $"bản sao lưu số {so}", lyDo);
    }

    public async Task<KetQua> PhucHoiTuTepAsync(Stream tep, string tenTep, string lyDo)
    {
        TepSaoLuu? t;
        DuLieu? d;
        try
        {
            t = await JsonSerializer.DeserializeAsync<TepSaoLuu>(tep);
            if (t == null || string.IsNullOrEmpty(t.DuLieu))
            {
                return KetQua.Fail("Tệp không đúng định dạng sao lưu của hệ thống.");
            }
            if (Bam(t.DuLieu) != t.MaBam)
            {
                return KetQua.Fail("Tệp sao lưu sai mã băm, có thể đã bị sửa đổi.");
            }
            if (t.PhienBan != PhienBan)
            {
                return KetQua.Fail("Tệp sao lưu thuộc phiên bản dữ liệu khác.");
            }
            d = JsonSerializer.Deserialize<DuLieu>(t.DuLieu, Json);
        }
        catch (JsonException)
        {
            return KetQua.Fail("Tệp không đúng định dạng sao lưu của hệ thống.");
        }
        if (d == null || d.NguoiDung.Count == 0 || d.DonVi.Count == 0)
        {
            return KetQua.Fail("Tệp sao lưu không có dữ liệu.");
        }
        await TaoAsync("Tự động trước khi phục hồi", tuDong: true);
        await ThayTheDuLieuAsync(async () => await ChepVaoAsync(d));
        await _nhatKy.GhiNgayAsync("Phục hồi", "SAOLUU", null, null, new { nguon = tenTep, tg_ban_sao_luu = t.Tg }, lyDo);
        return KetQua.Ok($"Đã phục hồi dữ liệu từ {tenTep}.");
    }

    public async Task<KetQua> KhoiPhucDuLieuMauAsync(string lyDo)
    {
        await TaoAsync("Tự động trước khi khôi phục dữ liệu mẫu", tuDong: true);
        await ThayTheDuLieuAsync(async () => await new DuLieuMauSeeder(_db, _hasher, _quyDinh).TaoAsync(Now, _cauHinh.MatKhauMau));
        await _nhatKy.GhiNgayAsync("Khôi phục dữ liệu mẫu", "SAOLUU", null, null, null, lyDo);
        return KetQua.Ok("Đã tạo lại dữ liệu mẫu.");
    }

    /// <summary>Xóa toàn bộ dữ liệu rồi ghi dữ liệu mới trong cùng một giao dịch; lỗi giữa chừng thì hoàn tác.</summary>
    private async Task ThayTheDuLieuAsync(Func<Task> ghiMoi)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();
        await _db.NhatKys.ExecuteDeleteAsync();
        await _db.ViPhams.ExecuteDeleteAsync();
        await _db.LuotRaVaos.ExecuteDeleteAsync();
        await _db.CapPhatGiays.ExecuteDeleteAsync();
        await _db.GiayRaVaos.ExecuteDeleteAsync();
        await _db.CtThiNgoaiNgus.ExecuteDeleteAsync();
        await _db.ThiNgoaiNgus.ExecuteDeleteAsync();
        await _db.RaNgoais.ExecuteDeleteAsync();
        await _db.TranhThus.ExecuteDeleteAsync();
        await _db.LichSuDangNhaps.ExecuteDeleteAsync();
        await _db.Set<IdentityUserClaim<int>>().ExecuteDeleteAsync();
        await _db.Set<IdentityUserLogin<int>>().ExecuteDeleteAsync();
        await _db.Set<IdentityUserToken<int>>().ExecuteDeleteAsync();
        await _db.NguoiDungs.ExecuteDeleteAsync();
        await _db.PhanQuyens.ExecuteDeleteAsync();
        await _db.Quyens.ExecuteDeleteAsync();
        await _db.NhomQuyens.ExecuteDeleteAsync();
        await _db.HocViens.ExecuteDeleteAsync();
        await _db.DonVis.Where(x => x.CapDv == CapDonVi.Lop || x.CapDv == CapDonVi.CoQuan).ExecuteDeleteAsync();
        await _db.DonVis.Where(x => x.CapDv == CapDonVi.DaiDoi).ExecuteDeleteAsync();
        await _db.DonVis.Where(x => x.CapDv == CapDonVi.TieuDoan).ExecuteDeleteAsync();
        await _db.DonVis.ExecuteDeleteAsync();
        await _db.ChucVus.ExecuteDeleteAsync();
        await _db.CapBacs.ExecuteDeleteAsync();
        _db.ChangeTracker.Clear();
        await ghiMoi();
        await tx.CommitAsync();
        _db.ChangeTracker.Clear();
        _quyen.XoaBoNhoDem();
        _phamVi.XoaBoNhoDem();
    }

    private async Task ChepVaoAsync(DuLieu d)
    {
        var laSqlServer = _db.Database.IsSqlServer();
        async Task Ghi<T>(List<T> rows, string bang, bool coIdentity) where T : class
        {
            if (!BangHopLe.Contains(bang))
            {
                throw new InvalidOperationException("Tên bảng không hợp lệ.");
            }
            if (rows.Count == 0)
            {
                return;
            }
            _db.Set<T>().AddRange(rows);
            if (laSqlServer && coIdentity)
            {
                // Tên bảng chỉ lấy từ danh sách hằng trong mã (không từ dữ liệu người dùng) nên không có nguy cơ SQL Injection.
#pragma warning disable EF1002
                await _db.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{bang}] ON");
                await _db.SaveChangesAsync();
                await _db.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [{bang}] OFF");
#pragma warning restore EF1002
            }
            else
            {
                await _db.SaveChangesAsync();
            }
            _db.ChangeTracker.Clear();
        }

        await Ghi(d.CapBac, "CAPBAC", false);
        await Ghi(d.ChucVu, "CHUCVU", false);
        await Ghi(d.NhomQuyen, "NHOMND", false);
        await Ghi(d.Quyen, "QUYEN", false);
        await Ghi(d.PhanQuyen, "PHANQUYEN", false);
        foreach (var cap in new[] { CapDonVi.HocVien, CapDonVi.CoQuan, CapDonVi.TieuDoan, CapDonVi.DaiDoi, CapDonVi.Lop })
        {
            await Ghi(d.DonVi.Where(x => x.CapDv == cap).ToList(), "DONVI", false);
        }
        await Ghi(d.HocVien, "HOCVIEN", false);
        await Ghi(d.NguoiDung, "NGUOIDUNG", true);
        await Ghi(d.LichSuDangNhap, "LSDANGNHAP", true);
        await Ghi(d.ThiNgoaiNgu, "THINGOAINGU", false);
        await Ghi(d.CtThiNgoaiNgu, "CT_THINGOAINGU", false);
        await Ghi(d.RaNgoai, "RANGOAI", true);
        await Ghi(d.TranhThu, "TRANHTHU", false);
        await Ghi(d.GiayRaVao, "GIAYRAVAO", false);
        await Ghi(d.CapPhatGiay, "CAPPHATGIAY", true);
        await Ghi(d.LuotRaVao, "LUOTRAVAO", true);
        await Ghi(d.ViPham, "VIPHAM", true);
        _db.GiuNguyenMaBam = true;
        try
        {
            await Ghi(d.NhatKy.OrderBy(n => n.MaNk).ToList(), "NHATKYHD", true);
        }
        finally
        {
            _db.GiuNguyenMaBam = false;
        }
    }
}
