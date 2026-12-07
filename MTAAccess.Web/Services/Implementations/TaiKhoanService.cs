using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Authorization;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Implementations;

public sealed class TaiKhoanService : ITaiKhoanService
{
    public const int SoLanSaiToiDa = 5;

    private readonly ApplicationDbContext _db;
    private readonly UserManager<NguoiDung> _users;
    private readonly SignInManager<NguoiDung> _signIn;
    private readonly INguoiDungHienTai _user;
    private readonly IPhanQuyenService _quyen;
    private readonly INhatKyService _nhatKy;
    private readonly ISaoLuuService _saoLuu;
    private readonly TimeProvider _clock;
    private readonly ILogger<TaiKhoanService> _log;

    public TaiKhoanService(ApplicationDbContext db, UserManager<NguoiDung> users, SignInManager<NguoiDung> signIn, INguoiDungHienTai user,
        IPhanQuyenService quyen, INhatKyService nhatKy, ISaoLuuService saoLuu, TimeProvider clock, ILogger<TaiKhoanService> log)
    {
        _db = db;
        _users = users;
        _signIn = signIn;
        _user = user;
        _quyen = quyen;
        _nhatKy = nhatKy;
        _saoLuu = saoLuu;
        _clock = clock;
        _log = log;
    }

    private const string SaiThongTin = "Tên đăng nhập hoặc mật khẩu không đúng.";

    public async Task<KetQua> DangNhapAsync(string tenDangNhap, string matKhau)
    {
        var ten = tenDangNhap.Trim().ToLowerInvariant();
        var tk = await _users.FindByNameAsync(ten);
        if (tk == null)
        {
            return KetQua.Fail(SaiThongTin);
        }
        var now = _clock.GetUtcNow();
        if (tk.DangBiKhoa(now))
        {
            await _nhatKy.GhiNgayAsync("Đăng nhập thất bại", "NGUOIDUNG", tk.Id, null, null, "Tài khoản đang bị khóa", tk.Id);
            return KetQua.Fail(tk.KhoaVinhVien
                ? "Tài khoản đã bị khóa. Liên hệ quản trị hệ thống."
                : $"Tài khoản tạm khóa đến {tk.LockoutEnd!.Value.ToLocalTime():dd/MM/yyyy HH:mm} do nhập sai mật khẩu nhiều lần.");
        }
        var kq = await _signIn.CheckPasswordSignInAsync(tk, matKhau, lockoutOnFailure: true);
        if (kq.Succeeded)
        {
            // Mỗi lần đăng nhập ghi một dòng LSDANGNHAP; mã dòng đưa vào phiên để ghi thời gian đăng xuất.
            var ls = await GhiLichSuAsync(tk.Id);
            await _signIn.SignInWithClaimsAsync(tk, isPersistent: false,
                new[] { new System.Security.Claims.Claim(MtaClaims.MaLsdn, ls.MaLsdn.ToString(System.Globalization.CultureInfo.InvariantCulture)) });
            await _nhatKy.GhiNgayAsync("Đăng nhập", "NGUOIDUNG", tk.Id, maTk: tk.Id);
            try
            {
                await _saoLuu.TuDongSaoLuuNeuCanAsync();
            }
            catch (Exception ex)
            {
                // Sao lưu tự động lỗi không được chặn việc đăng nhập.
                _log.LogWarning(ex, "Không tạo được bản sao lưu tự động.");
            }
            return KetQua.Ok();
        }
        // LSDANGNHAP chỉ lưu phiên đăng nhập thành công; lần nhập sai ghi vào nhật ký hoạt động.
        await _nhatKy.GhiNgayAsync("Đăng nhập thất bại", "NGUOIDUNG", tk.Id, maTk: tk.Id);
        if (kq.IsLockedOut)
        {
            return KetQua.Fail($"Nhập sai {SoLanSaiToiDa} lần liên tiếp. Tài khoản bị tạm khóa 15 phút.");
        }
        var lan = await _users.GetAccessFailedCountAsync(tk);
        return KetQua.Fail($"Tên đăng nhập hoặc mật khẩu không đúng (lần {lan}/{SoLanSaiToiDa}).");
    }

    private async Task<LichSuDangNhap> GhiLichSuAsync(int maNd)
    {
        var ls = new LichSuDangNhap { MaNd = maNd, TgDangNhap = _clock.GetLocalNow().DateTime };
        _db.LichSuDangNhaps.Add(ls);
        await _db.SaveChangesAsync();
        return ls;
    }

    public async Task DangXuatAsync()
    {
        if (_user.DaDangNhap)
        {
            if (_user.MaLsdn is long ma)
            {
                await _db.LichSuDangNhaps.Where(l => l.MaLsdn == ma && l.MaNd == _user.MaNd && l.TgDangXuat == null)
                    .ExecuteUpdateAsync(u => u.SetProperty(l => l.TgDangXuat, _clock.GetLocalNow().DateTime));
            }
            await _nhatKy.GhiNgayAsync("Đăng xuất", "NGUOIDUNG", _user.MaNd);
        }
        await _signIn.SignOutAsync();
    }

    public async Task<KetQua> DoiMatKhauAsync(DoiMatKhauViewModel vm)
    {
        var tk = await _users.FindByIdAsync(_user.MaNd.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (tk == null)
        {
            return KetQua.Fail("Không tìm thấy tài khoản.");
        }
        var kq = await _users.ChangePasswordAsync(tk, vm.MatKhauCu!, vm.MatKhauMoi!);
        if (!kq.Succeeded)
        {
            return KetQua.Fail(kq.Errors.Any(e => e.Code == "PasswordMismatch") ? "Mật khẩu hiện tại không đúng." : "Mật khẩu mới chưa đạt yêu cầu.");
        }
        await _nhatKy.GhiNgayAsync("Đổi mật khẩu", "NGUOIDUNG", tk.Id);
        await _signIn.RefreshSignInAsync(tk);
        return KetQua.Ok("Đã đổi mật khẩu.");
    }

    public async Task<TaiKhoanIndexViewModel> DanhSachAsync()
    {
        var list = await _db.NguoiDungs.AsNoTracking().Include(t => t.Nhom).Include(t => t.DonVi)
            .OrderBy(t => t.NhomQuyen).ThenBy(t => t.UserName).ToListAsync();
        var lanCuoi = await _db.LichSuDangNhaps.AsNoTracking()
            .GroupBy(l => l.MaNd).Select(g => new { g.Key, Tg = g.Max(x => x.TgDangNhap) }).ToDictionaryAsync(x => x.Key, x => x.Tg);
        var now = _clock.GetUtcNow();
        return new TaiKhoanIndexViewModel
        {
            MaTkHienTai = _user.MaNd,
            NguoiDung = list.Select(t => new DongTaiKhoan(t, t.DonVi?.TenDv ?? t.MaDv,
                t.Nhom?.TenNhom ?? string.Empty, t.DangBiKhoa(now), lanCuoi.TryGetValue(t.Id, out var tg) ? tg : null)).ToList()
        };
    }

    public async Task<TaiKhoanFormViewModel?> FormAsync(int? maTk)
    {
        var vm = new TaiKhoanFormViewModel();
        if (maTk != null)
        {
            var t = await _db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == maTk);
            if (t == null)
            {
                return null;
            }
            vm = new TaiKhoanFormViewModel { LaSua = true, MaNd = t.Id, TenDangNhap = t.UserName, NhomQuyen = t.NhomQuyen, MaDv = t.MaDv };
        }
        await NapLuaChonAsync(vm);
        return vm;
    }

    public async Task NapLuaChonAsync(TaiKhoanFormViewModel vm)
    {
        vm.CacNhom = await _db.NhomQuyens.OrderBy(n => n.MaNhom).Select(n => new SelectListItem(n.TenNhom, n.MaNhom.ToString(), n.MaNhom == vm.NhomQuyen)).ToListAsync();
        var dv = await _db.DonVis.AsNoTracking().OrderBy(d => d.CapDv).ThenBy(d => d.MaDv).ToListAsync();
        vm.CacDonVi = dv.Select(d => new SelectListItem($"{d.MaDv} - {d.TenDv}", d.MaDv, d.MaDv == vm.MaDv)).ToList();
    }

    public async Task<KetQua> LuuAsync(TaiKhoanFormViewModel vm)
    {
        var ten = vm.TenDangNhap!.Trim().ToLowerInvariant();
        if (!await _db.DonVis.AnyAsync(d => d.MaDv == vm.MaDv))
        {
            return KetQua.Fail("Đơn vị không tồn tại.");
        }
        if (!await _db.NhomQuyens.AnyAsync(n => n.MaNhom == vm.NhomQuyen))
        {
            return KetQua.Fail("Nhóm quyền không hợp lệ.");
        }
        if (!vm.LaSua)
        {
            if (string.IsNullOrEmpty(vm.MatKhau))
            {
                return KetQua.Fail("Chưa nhập mật khẩu ban đầu.");
            }
            if (await _users.FindByNameAsync(ten) != null)
            {
                return KetQua.Fail("Tên đăng nhập đã tồn tại.");
            }
            var t = new NguoiDung { UserName = ten, NhomQuyen = vm.NhomQuyen, MaDv = vm.MaDv!, LockoutEnabled = true };
            var kq = await _users.CreateAsync(t, vm.MatKhau);
            if (!kq.Succeeded)
            {
                return KetQua.Fail(kq.Errors.Select(e => e.Description).ToList(), "Không tạo được tài khoản.");
            }
            await _nhatKy.GhiNgayAsync("Thêm", "NGUOIDUNG", t.Id, null, new { ten_dangnhap = ten, ma_nhom = vm.NhomQuyen, ma_donvi = t.MaDv });
            return KetQua.Ok($"Đã tạo tài khoản {ten}.");
        }
        var tk = await _db.NguoiDungs.FirstOrDefaultAsync(x => x.Id == vm.MaNd);
        if (tk == null)
        {
            return KetQua.Fail("Không tìm thấy tài khoản.");
        }
        if (tk.Id == _user.MaNd && vm.NhomQuyen != (byte)NhomQuyenMa.QuanTri)
        {
            return KetQua.Fail("Không thể tự bỏ quyền quản trị của tài khoản đang đăng nhập.");
        }
        var cu = new { ma_nhom = tk.NhomQuyen, ma_donvi = tk.MaDv };
        tk.NhomQuyen = vm.NhomQuyen;
        tk.MaDv = vm.MaDv!;
        await _users.UpdateAsync(tk);
        // Đổi tem bảo mật để phiên đang mở của tài khoản này phải đăng nhập lại với quyền mới.
        await _users.UpdateSecurityStampAsync(tk);
        await _nhatKy.GhiNgayAsync("Sửa", "NGUOIDUNG", tk.Id, cu, new { ma_nhom = tk.NhomQuyen, ma_donvi = tk.MaDv });
        return KetQua.Ok($"Đã lưu tài khoản {tk.UserName}.");
    }

    public async Task<DatLaiMatKhauViewModel?> DatLaiMatKhauFormAsync(int maTk)
    {
        var ten = await _db.NguoiDungs.Where(t => t.Id == maTk).Select(t => t.UserName).FirstOrDefaultAsync();
        return ten == null ? null : new DatLaiMatKhauViewModel { MaNd = maTk, TenDangNhap = ten };
    }

    public async Task<KetQua> DatLaiMatKhauAsync(DatLaiMatKhauViewModel vm)
    {
        var tk = await _db.NguoiDungs.FirstOrDefaultAsync(t => t.Id == vm.MaNd);
        if (tk == null)
        {
            return KetQua.Fail("Không tìm thấy tài khoản.");
        }
        tk.PasswordHash = _users.PasswordHasher.HashPassword(tk, vm.MatKhauMoi!);
        tk.AccessFailedCount = 0;
        await _users.UpdateAsync(tk);
        await _users.UpdateSecurityStampAsync(tk);
        await _nhatKy.GhiNgayAsync("Đặt lại mật khẩu", "NGUOIDUNG", tk.Id);
        return KetQua.Ok($"Đã đặt lại mật khẩu cho {tk.UserName}.");
    }

    public async Task<KetQua> KhoaAsync(int maTk, bool khoa)
    {
        if (maTk == _user.MaNd)
        {
            return KetQua.Fail("Không thể tự khóa tài khoản đang đăng nhập.");
        }
        var tk = await _db.NguoiDungs.FirstOrDefaultAsync(t => t.Id == maTk);
        if (tk == null)
        {
            return KetQua.Fail("Không tìm thấy tài khoản.");
        }
        var cu = tk.LockoutEnd;
        await _users.SetLockoutEnabledAsync(tk, true);
        await _users.SetLockoutEndDateAsync(tk, khoa ? DateTimeOffset.MaxValue : null);
        await _users.ResetAccessFailedCountAsync(tk);
        await _users.UpdateSecurityStampAsync(tk);
        await _nhatKy.GhiNgayAsync(khoa ? "Khóa tài khoản" : "Mở khóa tài khoản", "NGUOIDUNG", tk.Id, new { khoa_den = cu }, new { khoa_den = tk.LockoutEnd });
        return KetQua.Ok(khoa ? $"Đã khóa tài khoản {tk.UserName}." : $"Đã mở khóa tài khoản {tk.UserName}.");
    }

    public async Task<PhanQuyenViewModel> PhanQuyenAsync()
    {
        var pq = await _db.PhanQuyens.AsNoTracking().ToListAsync();
        return new PhanQuyenViewModel
        {
            Nhom = await _db.NhomQuyens.AsNoTracking().OrderBy(n => n.MaNhom).ToListAsync(),
            MoDun = DanhMucMoDun.TatCa.Where(m => m.Ma != MaMoDun.TrangLamViec).OrderBy(m => m.Ma).Select(m => (m.Ma, m.TieuDe)).ToList(),
            Quyen = PhanQuyenService.GopTheoMoDun(pq).ToDictionary(x => $"{x.Key.MaNhom}:{x.Key.MaMoDun}", x => x.Value)
        };
    }

    public async Task<KetQua> LuuPhanQuyenAsync(IDictionary<string, string?> quyen)
    {
        var nhom = await _db.NhomQuyens.Select(n => n.MaNhom).ToListAsync();
        var moDun = DanhMucMoDun.TatCa.Where(m => m.Ma != MaMoDun.TrangLamViec).Select(m => m.Ma).ToHashSet();
        var moi = new List<PhanQuyen>();
        foreach (var (k, v) in quyen)
        {
            var p = k.Split(':');
            if (p.Length != 2 || !byte.TryParse(p[0], out var n) || !nhom.Contains(n) || !moDun.Contains(p[1]) || v is not ("X" or "C"))
            {
                continue;
            }
            moi.Add(new PhanQuyen { MaNhom = n, MaQuyen = Quyen.MaXem(p[1]) });
            if (v == "C")
            {
                moi.Add(new PhanQuyen { MaNhom = n, MaQuyen = Quyen.MaCapNhat(p[1]) });
            }
        }
        // Luôn giữ quyền quản trị người dùng cho nhóm Quản trị để không tự khóa mình khỏi hệ thống.
        moi.RemoveAll(x => x.MaNhom == (byte)NhomQuyenMa.QuanTri && (x.MaQuyen == Quyen.MaXem(MaMoDun.M01) || x.MaQuyen == Quyen.MaCapNhat(MaMoDun.M01)));
        moi.Add(new PhanQuyen { MaNhom = (byte)NhomQuyenMa.QuanTri, MaQuyen = Quyen.MaXem(MaMoDun.M01) });
        moi.Add(new PhanQuyen { MaNhom = (byte)NhomQuyenMa.QuanTri, MaQuyen = Quyen.MaCapNhat(MaMoDun.M01) });

        await using var tx = await _db.Database.BeginTransactionAsync();
        var cu = await _db.PhanQuyens.AsNoTracking().Select(x => new { ma_nhom = x.MaNhom, ma_quyen = x.MaQuyen }).ToListAsync();
        await _db.PhanQuyens.ExecuteDeleteAsync();
        _db.PhanQuyens.AddRange(moi);
        _nhatKy.Ghi("Sửa", "PHANQUYEN", null, cu, moi.Select(x => new { ma_nhom = x.MaNhom, ma_quyen = x.MaQuyen }));
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        _quyen.XoaBoNhoDem();
        return KetQua.Ok("Đã lưu phân quyền.");
    }
}
