using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class DanhMucService : IDanhMucService
{
    private readonly ApplicationDbContext _db;
    private readonly IPhanQuyenService _quyen;
    private readonly IPhamViService _phamVi;
    private readonly INhatKyService _nhatKy;
    private readonly Extensions.QuyDinh _quyDinh;

    public DanhMucService(ApplicationDbContext db, IPhanQuyenService quyen, IPhamViService phamVi, INhatKyService nhatKy, Extensions.QuyDinh quyDinh)
    {
        _quyDinh = quyDinh;
        _db = db;
        _quyen = quyen;
        _phamVi = phamVi;
        _nhatKy = nhatKy;
    }

    public async Task<DanhMucIndexViewModel> TrangAsync(string tab)
    {
        var sua = await _quyen.DuocCapNhatAsync(MaMoDun.M02);
        var cay = await _phamVi.CayAsync();
        switch (tab)
        {
            case "chuc_vu":
                var cvDung = (await _db.HocViens.Select(h => h.MaChucVu).Distinct().ToListAsync()).ToHashSet();
                return new DanhMucIndexViewModel { Tab = tab, DuocSua = sua, ChucVu = (await _db.ChucVus.AsNoTracking().OrderBy(x => x.MaChucVu).ToListAsync()).Select(x => new DongDanhMuc<ChucVu>(x, cvDung.Contains(x.MaChucVu))).ToList() };
            case "quy_dinh":
                // ERD không có bảng quy định: hiển thị cấu hình QuyDinh trong appsettings.json (chỉ đọc).
                return new DanhMucIndexViewModel
                {
                    Tab = tab, DuocSua = false,
                    KhungGio = _quyDinh.CacKhungGio().OrderBy(k => k.MaDv != null).ThenBy(k => k.MaDv).ThenBy(k => k.LoaiDon).ThenBy(k => k.Thu).ToList(),
                    TyLeVe = _quyDinh.TyLeVe.OrderBy(t => t.Key).Select(t => (t.Key, t.Value)).ToList(),
                    NamNhapHoc = _quyDinh.NamNhapHoc.OrderBy(t => t.Key).Select(t => (cay.Ten(t.Key), t.Value)).ToList(),
                    ThangLenNam = _quyDinh.ThangLenNam,
                    TenDonVi = cay.TatCa.ToDictionary(d => d.MaDv, d => d.TenDv)
                };
            default:
                var cbDung = (await _db.HocViens.Select(h => h.MaCapBac).Distinct().ToListAsync()).ToHashSet();
                return new DanhMucIndexViewModel { Tab = "cap_bac", DuocSua = sua, CapBac = (await _db.CapBacs.AsNoTracking().OrderBy(x => x.MaCapBac).ToListAsync()).Select(x => new DongDanhMuc<CapBac>(x, cbDung.Contains(x.MaCapBac))).ToList() };
        }
    }

    // ---------- Đơn vị ----------
    public async Task<DonViIndexViewModel> DonViAsync()
    {
        var list = await _db.DonVis.AsNoTracking().OrderByDescending(d => d.CapDv).ThenBy(d => d.MaDv).ToListAsync();
        var dung = (await _db.DonVis.Where(d => d.MaDvCha != null).Select(d => d.MaDvCha!).ToListAsync())
            .Concat(await _db.HocViens.Select(h => h.MaLop).Distinct().ToListAsync())
            .Concat(await _db.NguoiDungs.Select(c => c.MaDv).Distinct().ToListAsync())
            .Concat(await _db.GiayRaVaos.Select(c => c.MaDv).Distinct().ToListAsync()).ToHashSet();
        return new DonViIndexViewModel
        {
            DuocSua = await _quyen.DuocCapNhatAsync(MaMoDun.M02),
            DonVi = list.Select(d => new DongDanhMuc<DonVi>(d, dung.Contains(d.MaDv))).ToList(),
            TenDonVi = list.ToDictionary(d => d.MaDv, d => d.TenDv)
        };
    }

    public async Task<DonViFormViewModel?> FormDonViAsync(string? maDv)
    {
        var vm = new DonViFormViewModel();
        if (maDv != null)
        {
            var d = await _db.DonVis.AsNoTracking().FirstOrDefaultAsync(x => x.MaDv == maDv);
            if (d == null)
            {
                return null;
            }
            vm = new DonViFormViewModel { LaSua = true, MaDv = d.MaDv, TenDv = d.TenDv, CapDv = d.CapDv, MaDvCha = d.MaDvCha };
        }
        await NapLuaChonDonViAsync(vm);
        return vm;
    }

    public async Task NapLuaChonDonViAsync(DonViFormViewModel vm) =>
        vm.CacDonViCha = await _db.DonVis.AsNoTracking().Where(d => d.CapDv > CapDonVi.Lop && d.CapDv != CapDonVi.CoQuan && d.MaDv != vm.MaDv).OrderByDescending(d => d.CapDv).ThenBy(d => d.MaDv)
            .Select(d => new SelectListItem(d.TenDv, d.MaDv, d.MaDv == vm.MaDvCha)).ToListAsync();

    public async Task<KetQua> LuuDonViAsync(DonViFormViewModel vm)
    {
        var maDv = vm.MaDv!.Trim().ToUpperInvariant();
        var cha = vm.MaDvCha == null ? null : await _db.DonVis.AsNoTracking().FirstOrDefaultAsync(d => d.MaDv == vm.MaDvCha);
        if (vm.CapDv != CapDonVi.HocVien && cha == null)
        {
            return KetQua.Fail("Phải chọn đơn vị cấp trên.");
        }
        if (cha != null && (cha.CapDv == CapDonVi.CoQuan || (vm.CapDv == CapDonVi.CoQuan ? cha.CapDv != CapDonVi.HocVien : cha.CapDv <= vm.CapDv)))
        {
            return KetQua.Fail("Đơn vị cấp trên phải có cấp cao hơn đơn vị đang lưu (cơ quan, vệ binh trực thuộc Học viện).");
        }
        if (cha != null && (await _phamVi.CayAsync()).ThuocVe(cha.MaDv, maDv))
        {
            return KetQua.Fail("Không được chọn đơn vị cấp dưới làm cấp trên.");
        }
        if (!vm.LaSua)
        {
            if (await _db.DonVis.AnyAsync(d => d.MaDv == maDv))
            {
                return KetQua.Fail("Mã đơn vị đã tồn tại.");
            }
            var d = new DonVi { MaDv = maDv, TenDv = vm.TenDv!.Trim(), CapDv = vm.CapDv, MaDvCha = cha?.MaDv };
            _db.DonVis.Add(d);
            _nhatKy.Ghi("Thêm", "DONVI", maDv, null, new { d.TenDv, d.CapDv, d.MaDvCha });
        }
        else
        {
            var d = await _db.DonVis.FirstOrDefaultAsync(x => x.MaDv == maDv);
            if (d == null)
            {
                return KetQua.Fail("Không tìm thấy đơn vị.");
            }
            var cu = new { d.TenDv, d.CapDv, d.MaDvCha };
            d.TenDv = vm.TenDv!.Trim();
            d.CapDv = vm.CapDv;
            d.MaDvCha = cha?.MaDv;
            _nhatKy.Ghi("Sửa", "DONVI", maDv, cu, new { d.TenDv, d.CapDv, d.MaDvCha });
        }
        await _db.SaveChangesAsync();
        _phamVi.XoaBoNhoDem();
        return KetQua.Ok("Đã lưu đơn vị.");
    }

    public async Task<KetQua> XoaDonViAsync(string maDv)
    {
        var d = await _db.DonVis.FirstOrDefaultAsync(x => x.MaDv == maDv);
        if (d == null)
        {
            return KetQua.Fail("Không tìm thấy đơn vị.");
        }
        var dangDung = await _db.DonVis.AnyAsync(x => x.MaDvCha == maDv) || await _db.HocViens.AnyAsync(h => h.MaLop == maDv)
                       || await _db.NguoiDungs.AnyAsync(c => c.MaDv == maDv) || await _db.GiayRaVaos.AnyAsync(g => g.MaDv == maDv)
                       || await _db.ThiNgoaiNgus.AnyAsync(x => x.MaDvDeNghi == maDv);
        if (dangDung)
        {
            return KetQua.Fail("Đơn vị đang được sử dụng, không xóa được.");
        }
        _db.DonVis.Remove(d);
        _nhatKy.Ghi("Xóa", "DONVI", maDv, new { d.TenDv, d.CapDv, d.MaDvCha });
        await _db.SaveChangesAsync();
        _phamVi.XoaBoNhoDem();
        return KetQua.Ok("Đã xóa đơn vị.");
    }

    // ---------- Cấp bậc, chức vụ ----------
    public async Task<DanhMucTenFormViewModel?> FormTenAsync(string loai, byte? ma)
    {
        loai = loai == "chuc_vu" ? "chuc_vu" : "cap_bac";
        if (ma == null)
        {
            var max = loai == "chuc_vu" ? await _db.ChucVus.MaxAsync(x => (int?)x.MaChucVu) ?? 0 : await _db.CapBacs.MaxAsync(x => (int?)x.MaCapBac) ?? 0;
            return max >= 255 ? null : new DanhMucTenFormViewModel { Loai = loai, Ma = (byte)(max + 1) };
        }
        var ten = loai == "chuc_vu"
            ? await _db.ChucVus.Where(x => x.MaChucVu == ma).Select(x => x.TenChucVu).FirstOrDefaultAsync()
            : await _db.CapBacs.Where(x => x.MaCapBac == ma).Select(x => x.TenCapBac).FirstOrDefaultAsync();
        return ten == null ? null : new DanhMucTenFormViewModel { Loai = loai, Ma = ma.Value, Ten = ten, LaSua = true };
    }

    public async Task<KetQua> LuuTenAsync(DanhMucTenFormViewModel vm)
    {
        var ten = vm.Ten!.Trim();
        if (vm.Loai == "chuc_vu")
        {
            var x = await _db.ChucVus.FirstOrDefaultAsync(c => c.MaChucVu == vm.Ma);
            if (!vm.LaSua && x != null)
            {
                return KetQua.Fail("Mã đã tồn tại.");
            }
            if (x == null)
            {
                _db.ChucVus.Add(new ChucVu { MaChucVu = vm.Ma, TenChucVu = ten });
                _nhatKy.Ghi("Thêm", "CHUCVU", vm.Ma, null, new { ten_chuc_vu = ten });
            }
            else
            {
                _nhatKy.Ghi("Sửa", "CHUCVU", vm.Ma, x.TenChucVu, ten);
                x.TenChucVu = ten;
            }
        }
        else
        {
            var x = await _db.CapBacs.FirstOrDefaultAsync(c => c.MaCapBac == vm.Ma);
            if (!vm.LaSua && x != null)
            {
                return KetQua.Fail("Mã đã tồn tại.");
            }
            if (x == null)
            {
                _db.CapBacs.Add(new CapBac { MaCapBac = vm.Ma, TenCapBac = ten.Length > 30 ? ten[..30] : ten });
                _nhatKy.Ghi("Thêm", "CAPBAC", vm.Ma, null, new { ten_cap_bac = ten });
            }
            else
            {
                _nhatKy.Ghi("Sửa", "CAPBAC", vm.Ma, x.TenCapBac, ten);
                x.TenCapBac = ten.Length > 30 ? ten[..30] : ten;
            }
        }
        await _db.SaveChangesAsync();
        return KetQua.Ok($"Đã lưu {vm.TieuDe}.");
    }

    public async Task<KetQua> XoaTenAsync(string loai, byte ma)
    {
        if (loai == "chuc_vu")
        {
            var x = await _db.ChucVus.FirstOrDefaultAsync(c => c.MaChucVu == ma);
            if (x == null || await _db.HocViens.AnyAsync(h => h.MaChucVu == ma))
            {
                return KetQua.Fail("Chức vụ đang được sử dụng, không xóa được.");
            }
            _db.ChucVus.Remove(x);
            _nhatKy.Ghi("Xóa", "CHUCVU", ma, x);
        }
        else
        {
            var x = await _db.CapBacs.FirstOrDefaultAsync(c => c.MaCapBac == ma);
            if (x == null || await _db.HocViens.AnyAsync(h => h.MaCapBac == ma))
            {
                return KetQua.Fail("Cấp bậc đang được sử dụng, không xóa được.");
            }
            _db.CapBacs.Remove(x);
            _nhatKy.Ghi("Xóa", "CAPBAC", ma, x);
        }
        await _db.SaveChangesAsync();
        return KetQua.Ok("Đã xóa.");
    }
}
