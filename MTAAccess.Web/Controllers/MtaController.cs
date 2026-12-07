using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Models.NghiepVu;

namespace MTAAccess.Web.Controllers;

/// <summary>Lớp cơ sở cho các Controller: thông báo sau chuyển trang và chuyển lỗi nghiệp vụ vào ModelState.</summary>
public abstract class MtaController : Controller
{
    protected void BaoThanhCong(string noiDung) => ThongBao.Dat(TempData, LoaiThongBao.ThanhCong, noiDung);
    protected void BaoLoi(string noiDung) => ThongBao.Dat(TempData, LoaiThongBao.Loi, noiDung);
    protected void BaoCanhBao(string noiDung) => ThongBao.Dat(TempData, LoaiThongBao.CanhBao, noiDung);

    /// <summary>Ghi kết quả vào thông báo rồi chuyển hướng (mẫu Post/Redirect/Get).</summary>
    protected IActionResult SauKhiXuLy(KetQua kq, IActionResult chuyenTiep)
    {
        if (kq.ThanhCong)
        {
            BaoThanhCong(kq.ThongBao);
        }
        else
        {
            BaoLoi(kq.Loi.Count > 1 ? string.Join(" ", kq.Loi) : kq.ThongBao);
        }
        return chuyenTiep;
    }

    /// <summary>Đưa các lỗi nghiệp vụ vào ModelState để hiển thị lại trên form.</summary>
    protected void ThemLoi(KetQua kq)
    {
        foreach (var l in kq.Loi)
        {
            ModelState.AddModelError(string.Empty, l);
        }
        if (kq.Loi.Count == 0 && !kq.ThanhCong && !kq.CanXacNhan && !string.IsNullOrEmpty(kq.ThongBao))
        {
            ModelState.AddModelError(string.Empty, kq.ThongBao);
        }
    }

    /// <summary>Chỉ chuyển hướng trong nội bộ ứng dụng (chống Open Redirect).</summary>
    protected IActionResult VeTrang(string? returnUrl, string action, string? controller = null, object? routeValues = null) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(action, controller, routeValues);
}
