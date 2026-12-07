using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class LichSuService : ILichSuService
{
    private const int CoTrang = 25;
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IDangKyTruyVanService _truyVan;
    private readonly INhatKyService _nhatKy;

    public LichSuService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IDangKyTruyVanService truyVan, INhatKyService nhatKy)
    {
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _truyVan = truyVan;
        _nhatKy = nhatKy;
    }

    private async Task<List<DangKyInfo>> LocAsync(LichSuLocViewModel loc)
    {
        var now = _truyVan.Now;
        loc.TuNgay ??= DateOnly.FromDateTime(now.AddDays(-30));
        loc.DenNgay ??= DateOnly.FromDateTime(now);
        var a = loc.TuNgay.Value.ToDateTime(TimeOnly.MinValue);
        var b = loc.DenNgay.Value.ToDateTime(TimeOnly.MinValue).AddDays(1);
        var cay = await _phamVi.CayAsync();
        var lopLoc = string.IsNullOrEmpty(loc.DonVi) ? null : cay.LopTrong(loc.DonVi);
        var loai = loc.Loai;
        var tk = loc.TuKhoa?.Trim();
        var list = await _truyVan.TrongPhamViAsync(d => d.TgDi >= a && d.TgDi < b
            && (lopLoc == null || lopLoc.Contains(d.HocVien!.MaLop)));
        // Loại ra ngoài suy ra từ bảng con (RANGOAI, TRANHTHU, CT_THINGOAINGU) và từ khóa lọc trong bộ nhớ
        // để không phân biệt hoa thường trên mọi hệ quản trị CSDL.
        IEnumerable<DangKyInfo> q = list.Where(i => (string.IsNullOrEmpty(loai) || i.DangKy.MaLoai == loai)
            && (i.CapGiay != null || (!i.DungVe && i.DaDuocDuyet)) && KhopTuKhoa(i.HocVien, tk));
        q = loc.KetQua switch
        {
            "dung" => q.Where(i => i.Vao != null && i.PhutMuon == 0),
            "muon" => q.Where(i => i.PhutMuon > 0 || i.TrangThai == TrangThaiDangKy.QuaGio),
            "khong" => q.Where(i => i.TrangThai == TrangThaiDangKy.KhongRa),
            _ => q
        };
        return q.OrderByDescending(i => i.DangKy.TgDi).ToList();
    }

    public async Task<LichSuIndexViewModel> TimKiemAsync(LichSuLocViewModel loc)
    {
        var list = await LocAsync(loc);
        var cay = await _phamVi.CayAsync();
        var donVi = cay.TatCa.Where(d => d.CapDv <= CapDonVi.DaiDoi && cay.ThuocVe(d.MaDv, _user.MaDonVi))
            .OrderByDescending(d => d.CapDv).ThenBy(d => d.MaDv).ToList();
        return new LichSuIndexViewModel
        {
            Loc = loc,
            Trang = TrangDuLieu<DangKyInfo>.Tao(list, loc.Trang, CoTrang),
            CacDonVi = donVi.Count > 1 ? donVi.Select(d => new SelectListItem(d.TenDv, d.MaDv, d.MaDv == loc.DonVi)).ToList() : Array.Empty<SelectListItem>(),
            CacLoai = LoaiRaNgoai.TatCa.Select(l => new SelectListItem(l.TenLoai, l.MaLoai, l.MaLoai == loc.Loai)).ToList(),
            TongSo = list.Count,
            DungGio = list.Count(i => i.Vao != null && i.PhutMuon == 0),
            VeMuon = list.Count(i => i.PhutMuon > 0),
            KhongRa = list.Count(i => i.TrangThai == TrangThaiDangKy.KhongRa),
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv)
        };
    }

    public async Task<byte[]> XuatCsvAsync(LichSuLocViewModel loc)
    {
        var list = await LocAsync(loc);
        var cay = await _phamVi.CayAsync();
        var dong = list.Select(i => new object?[]
        {
            ThoiGian.Ngay(i.DangKy.TgDi), i.HocVien.MaHv, i.HocVien.HoTen, cay.Ten(i.MaLop), i.Loai.TenLoai, i.DangKy.NoiDen,
            ThoiGian.NgayGio(i.DangKy.TgDi), ThoiGian.NgayGio(i.DangKy.TgVe), ThoiGian.NgayGio(i.Ra?.TgGhi), ThoiGian.NgayGio(i.Vao?.TgGhi),
            i.GiayTo, i.PhutMuon > 0 ? $"Muộn {i.PhutMuon} phút" : i.VanBan
        });
        var bytes = TepCsv.Tao(["Ngày", "Mã HV", "Họ tên", "Lớp", "Loại", "Nơi đến", "Được đi", "Phải về", "Ra", "Vào", "Giấy tờ", "Kết quả"], dong);
        await _nhatKy.GhiNgayAsync("Xuất dữ liệu", "LUOTRAVAO", null, null, new { so_dong = list.Count, loc.TuNgay, loc.DenNgay });
        return bytes;
    }

    public async Task<HoSoHocVienViewModel?> HoSoHocVienAsync(string maHv)
    {
        var hv = await _db.HocViens.AsNoTracking().Include(h => h.CapBac).Include(h => h.ChucVu).FirstOrDefaultAsync(h => h.MaHv == maHv);
        if (hv == null || !(await _phamVi.LopCuaToiAsync()).Contains(hv.MaLop))
        {
            return null;
        }
        var cay = await _phamVi.CayAsync();
        var now = _truyVan.Now;
        var dks = (await _truyVan.TatCaAsync(d => d.MaHv == maHv)).OrderByDescending(i => i.DangKy.TgDi).ToList();
        var thang = dks.Where(i => i.DangKy.TgDi.Year == now.Year && i.DangKy.TgDi.Month == now.Month && i.Ra != null).ToList();
        var vps = await _db.ViPhams.AsNoTracking().Where(v => v.MaHv == maHv).OrderByDescending(v => v.Tg).ToListAsync();
        return new HoSoHocVienViewModel
        {
            HocVien = hv,
            TenLop = cay.Ten(hv.MaLop),
            TenDaiDoi = cay.TenDaiDoi(hv.MaLop),
            RaNgoaiThangNay = thang.Count,
            TranhThuThangNay = thang.Count(i => MaLoaiRaNgoai.LaTranhThu(i.DangKy.MaLoai)),
            ViPham30Ngay = vps.Count(v => v.Tg >= now.AddDays(-30)),
            DangKys = dks.Take(30).ToList(),
            TongDangKy = dks.Count,
            ViPhams = vps
        };
    }

    internal static bool KhopTuKhoa(HocVien h, string? tk) =>
        string.IsNullOrWhiteSpace(tk) || h.MaHv.Contains(tk.Trim(), StringComparison.OrdinalIgnoreCase)
                                      || h.HoTen.Contains(tk.Trim(), StringComparison.CurrentCultureIgnoreCase);

    public async Task<TraCuuViewModel> TraCuuAsync(string? tuKhoa)
    {
        var tk = (tuKhoa ?? string.Empty).Trim();
        var cay = await _phamVi.CayAsync();
        if (tk.Length == 0)
        {
            return new TraCuuViewModel();
        }
        var lops = await _phamVi.LopCuaToiAsync();
        var list = (await _db.HocViens.AsNoTracking().Where(h => lops.Contains(h.MaLop)).OrderBy(h => h.MaHv).ToListAsync())
            .Where(h => KhopTuKhoa(h, tk)).Take(50).ToList();
        return new TraCuuViewModel
        {
            TuKhoa = tk,
            KetQua = list,
            TenLop = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv),
            TenDaiDoi = cay.TatCa.Where(d => d.CapDv == CapDonVi.Lop).ToDictionary(d => d.MaDv, d => cay.TenDaiDoi(d.MaDv))
        };
    }
}
