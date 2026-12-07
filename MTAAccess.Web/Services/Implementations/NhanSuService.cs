using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class NhanSuService : INhanSuService
{
    private const int CoTrang = 25;
    private readonly ApplicationDbContext _db;
    private readonly INguoiDungHienTai _user;
    private readonly IPhamViService _phamVi;
    private readonly IPhanQuyenService _quyen;
    private readonly INhatKyService _nhatKy;

    public NhanSuService(ApplicationDbContext db, INguoiDungHienTai user, IPhamViService phamVi, IPhanQuyenService quyen, INhatKyService nhatKy)
    {
        _db = db;
        _user = user;
        _phamVi = phamVi;
        _quyen = quyen;
        _nhatKy = nhatKy;
    }

    private bool LaQuanTri => _user.NhomQuyen == NhomQuyenMa.QuanTri;

    public async Task<HocVienIndexViewModel> HocVienAsync(NhanSuLocViewModel loc)
    {
        var cay = await _phamVi.CayAsync();
        var lops = await _phamVi.LopCuaToiAsync();
        var donVi = cay.TatCa.Where(d => d.CapDv <= CapDonVi.DaiDoi && cay.ThuocVe(d.MaDv, _user.MaDonVi))
            .OrderByDescending(d => d.CapDv).ThenBy(d => d.MaDv).ToList();
        var list = (await _db.HocViens.AsNoTracking().Include(h => h.CapBac).Include(h => h.ChucVu)
                .Where(h => lops.Contains(h.MaLop)).OrderBy(h => h.MaHv).ToListAsync())
            .Where(h => string.IsNullOrEmpty(loc.DonVi) || cay.ThuocVe(h.MaLop, loc.DonVi))
            .Where(h => LichSuService.KhopTuKhoa(h, loc.TuKhoa)).ToList();
        var dung = (await DaCoDuLieuAsync())
            .Concat(await _db.ViPhams.Select(v => v.MaHv).Distinct().ToListAsync()).ToHashSet();
        var quanSo = await _db.HocViens.Where(h => lops.Contains(h.MaLop)).GroupBy(h => h.MaLop).Select(g => new { g.Key, N = g.Count() }).ToListAsync();
        return new HocVienIndexViewModel
        {
            Loc = loc,
            Trang = TrangDuLieu<DongDanhMuc<HocVien>>.Tao(list.Select(h => new DongDanhMuc<HocVien>(h, dung.Contains(h.MaHv))), loc.Trang, CoTrang),
            CacDonVi = donVi.Count > 1 ? donVi.Select(d => new SelectListItem(d.TenDv, d.MaDv, d.MaDv == loc.DonVi)).ToList() : Array.Empty<SelectListItem>(),
            QuanSo = quanSo.OrderBy(x => x.Key).Select(x => (cay.Ten(x.Key), x.N)).ToList(),
            DuocSua = await _quyen.DuocCapNhatAsync(MaMoDun.M03),
            TenDonVi = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv)
        };
    }

    public async Task<HocVienFormViewModel?> FormHocVienAsync(string? maHv)
    {
        var vm = new HocVienFormViewModel { MaCapBac = 2, MaChucVu = 1 };
        if (maHv != null)
        {
            var h = await _db.HocViens.AsNoTracking().FirstOrDefaultAsync(x => x.MaHv == maHv);
            if (h == null || !(await _phamVi.LopCuaToiAsync()).Contains(h.MaLop))
            {
                return null;
            }
            vm = new HocVienFormViewModel { LaSua = true, MaHv = h.MaHv, HoTen = h.HoTen, MaCapBac = h.MaCapBac, MaChucVu = h.MaChucVu, MaLop = h.MaLop };
        }
        await NapLuaChonAsync(vm);
        return vm;
    }

    public async Task NapLuaChonAsync(HocVienFormViewModel vm)
    {
        var cay = await _phamVi.CayAsync();
        var lops = await _phamVi.LopCuaToiAsync();
        vm.CacCapBac = await _db.CapBacs.OrderBy(c => c.MaCapBac).Select(c => new SelectListItem(c.TenCapBac, c.MaCapBac.ToString(), c.MaCapBac == vm.MaCapBac)).ToListAsync();
        vm.CacChucVu = await _db.ChucVus.OrderBy(c => c.MaChucVu).Select(c => new SelectListItem(c.TenChucVu, c.MaChucVu.ToString(), c.MaChucVu == vm.MaChucVu)).ToListAsync();
        vm.CacLop = lops.Select(l => new SelectListItem(cay.Ten(l), l, l == vm.MaLop)).ToList();
    }

    public async Task<KetQua> LuuHocVienAsync(HocVienFormViewModel vm)
    {
        var ma = vm.MaHv!.Trim().ToUpperInvariant();
        if (!(await _phamVi.LopCuaToiAsync()).Contains(vm.MaLop!))
        {
            return KetQua.Fail("Lớp ngoài phạm vi quản lý.");
        }
        if (!await _db.CapBacs.AnyAsync(c => c.MaCapBac == vm.MaCapBac) || !await _db.ChucVus.AnyAsync(c => c.MaChucVu == vm.MaChucVu))
        {
            return KetQua.Fail("Cấp bậc hoặc chức vụ không hợp lệ.");
        }
        var h = await _db.HocViens.FirstOrDefaultAsync(x => x.MaHv == ma);
        if (!vm.LaSua)
        {
            if (h != null)
            {
                return KetQua.Fail("Mã học viên đã tồn tại.");
            }
            h = new HocVien { MaHv = ma };
            _db.HocViens.Add(h);
        }
        else if (h == null || !(await _phamVi.LopCuaToiAsync()).Contains(h.MaLop))
        {
            return KetQua.Fail("Không tìm thấy học viên trong phạm vi quản lý.");
        }
        var cu = vm.LaSua ? new { h.HoTen, h.MaCapBac, h.MaChucVu, h.MaLop } : null;
        h.HoTen = vm.HoTen!.Trim();
        h.MaCapBac = vm.MaCapBac;
        h.MaChucVu = vm.MaChucVu;
        h.MaLop = vm.MaLop!;
        _nhatKy.Ghi(vm.LaSua ? "Sửa" : "Thêm", "HOCVIEN", ma, cu, new { h.HoTen, h.MaCapBac, h.MaChucVu, h.MaLop });
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã lưu học viên {h.HoTen}.");
    }

    /// <summary>Mã các học viên đã có đơn (RANGOAI, TRANHTHU, CT_THINGOAINGU) hoặc lượt ra vào: không xóa được.</summary>
    private async Task<List<string>> DaCoDuLieuAsync(string? maHv = null)
    {
        var kq = new List<string>();
        kq.AddRange(await _db.RaNgoais.Where(x => maHv == null || x.MaHv == maHv).Select(x => x.MaHv).Distinct().ToListAsync());
        kq.AddRange(await _db.TranhThus.Where(x => maHv == null || x.MaHv == maHv).Select(x => x.MaHv).Distinct().ToListAsync());
        kq.AddRange(await _db.CtThiNgoaiNgus.Where(x => maHv == null || x.MaHv == maHv).Select(x => x.MaHv).Distinct().ToListAsync());
        kq.AddRange(await _db.LuotRaVaos.Where(x => maHv == null || x.MaHv == maHv).Select(x => x.MaHv).Distinct().ToListAsync());
        kq.AddRange(await _db.ViPhams.Where(x => maHv == null || x.MaHv == maHv).Select(x => x.MaHv).Distinct().ToListAsync());
        return kq;
    }

    public async Task<KetQua> XoaHocVienAsync(string maHv)
    {
        var h = await _db.HocViens.FirstOrDefaultAsync(x => x.MaHv == maHv);
        if (h == null || !(await _phamVi.LopCuaToiAsync()).Contains(h.MaLop))
        {
            return KetQua.Fail("Không tìm thấy học viên trong phạm vi quản lý.");
        }
        if ((await DaCoDuLieuAsync(maHv)).Count > 0)
        {
            return KetQua.Fail("Học viên đã có dữ liệu ra vào hoặc vi phạm, không xóa được.");
        }
        _db.HocViens.Remove(h);
        _nhatKy.Ghi("Xóa", "HOCVIEN", maHv, new { h.HoTen, h.MaLop });
        await _db.SaveChangesAsync();
        return KetQua.Ok("Đã xóa học viên.");
    }
}
