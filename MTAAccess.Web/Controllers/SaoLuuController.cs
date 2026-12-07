using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M15. Sao lưu và phục hồi dữ liệu. Phục hồi bắt buộc nhập lý do, tự sao lưu trước khi thực hiện, ghi nhật ký.</summary>
[QuyenMoDun(MaMoDun.M15)]
public sealed class SaoLuuController : MtaController
{
    private const long KichThuocTepToiDa = 50 * 1024 * 1024;
    private readonly ISaoLuuService _saoLuu;
    private readonly UserManager<NguoiDung> _users;

    public SaoLuuController(ISaoLuuService saoLuu, UserManager<NguoiDung> users)
    {
        _saoLuu = saoLuu;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _saoLuu.TrangAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public async Task<IActionResult> Tao(string? ghiChu)
    {
        if (ghiChu?.Length > 200)
        {
            ghiChu = ghiChu[..200];
        }
        return SauKhiXuLy(await _saoLuu.TaoAsync(ghiChu), RedirectToAction(nameof(Index)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public async Task<IActionResult> TuDong(bool bat) => SauKhiXuLy(await _saoLuu.DatTuDongAsync(bat), RedirectToAction(nameof(Index)));

    [HttpGet]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public IActionResult TaiVe(int id)
    {
        var tep = _saoLuu.TaiVe(id);
        return tep == null ? NotFound() : File(tep.Value.Noi, "application/json", tep.Value.TenTep);
    }

    [HttpGet]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public async Task<IActionResult> XuatHienTai()
    {
        var (noi, ten) = await _saoLuu.XuatHienTaiAsync();
        return File(noi, "application/json", ten);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public async Task<IActionResult> Xoa(int id) => SauKhiXuLy(await _saoLuu.XoaAsync(id), RedirectToAction(nameof(Index)));

    /// <summary>Trang xác nhận (nhập lý do) cho phục hồi một bản sao lưu hoặc khôi phục dữ liệu mẫu.</summary>
    [HttpGet]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public IActionResult XacNhan(string hanhDong, int? so)
    {
        var b = so.HasValue ? _saoLuu.DanhSach().FirstOrDefault(x => x.So == so) : null;
        if (hanhDong == "phuc_hoi" && (b == null || !b.ToanVen))
        {
            return NotFound();
        }
        var vm = new XacNhanLyDoViewModel
        {
            HanhDong = hanhDong == "phuc_hoi" ? "phuc_hoi" : "du_lieu_mau",
            So = b?.So,
            NoiDung = b != null
                ? $"Phục hồi dữ liệu về thời điểm {b.Tg:dd/MM/yyyy HH:mm}? Các thay đổi sau thời điểm này sẽ mất (hệ thống tự sao lưu trước khi phục hồi)."
                : "Xóa toàn bộ dữ liệu hiện tại và khởi tạo lại dữ liệu ban đầu? Hệ thống tự sao lưu trước khi thực hiện."
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    public async Task<IActionResult> XacNhan(XacNhanLyDoViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var kq = vm.HanhDong == "phuc_hoi" && vm.So.HasValue
            ? await _saoLuu.PhucHoiAsync(vm.So.Value, vm.LyDo!.Trim())
            : await _saoLuu.KhoiPhucDuLieuMauAsync(vm.LyDo!.Trim());
        return await SauPhucHoiAsync(kq);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [QuyenMoDun(MaMoDun.M15, MucQuyen.CapNhat)]
    [RequestSizeLimit(KichThuocTepToiDa)]
    public async Task<IActionResult> PhucHoiTuTep(IFormFile? tep, string? lyDo)
    {
        if (tep == null || tep.Length == 0 || tep.Length > KichThuocTepToiDa || !tep.FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            BaoLoi("Chọn tệp sao lưu định dạng .json (tối đa 50 MB).");
            return RedirectToAction(nameof(Index));
        }
        if (string.IsNullOrWhiteSpace(lyDo) || lyDo.Length > 200)
        {
            BaoLoi("Phải nhập lý do phục hồi (tối đa 200 ký tự).");
            return RedirectToAction(nameof(Index));
        }
        await using var s = tep.OpenReadStream();
        return await SauPhucHoiAsync(await _saoLuu.PhucHoiTuTepAsync(s, "tệp " + Path.GetFileName(tep.FileName), lyDo.Trim()));
    }

    /// <summary>Sau khi thay toàn bộ dữ liệu: nếu tài khoản đang đăng nhập không còn thì đăng xuất.</summary>
    private async Task<IActionResult> SauPhucHoiAsync(Models.NghiepVu.KetQua kq)
    {
        if (kq.ThanhCong && await _users.GetUserAsync(User) == null)
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            ThongBao.Dat(TempData, LoaiThongBao.CanhBao, kq.ThongBao + " Tài khoản hiện tại không có trong dữ liệu đã phục hồi, vui lòng đăng nhập lại.");
            return RedirectToAction("Login", "Account");
        }
        return SauKhiXuLy(kq, RedirectToAction(nameof(Index)));
    }
}
