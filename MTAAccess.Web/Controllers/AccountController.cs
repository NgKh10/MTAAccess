using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MTAAccess.Web.Services.Interfaces;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Controllers;

/// <summary>M01. Đăng nhập, đăng xuất, đổi mật khẩu (ASP.NET Core Identity trên bảng tai_khoan).</summary>
public sealed class AccountController : MtaController
{
    private readonly ITaiKhoanService _taiKhoan;

    public AccountController(ITaiKhoanService taiKhoan)
    {
        _taiKhoan = taiKhoan;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View(new DangNhapViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(DangNhapViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.MatKhau = null;
            return View(vm);
        }
        var kq = await _taiKhoan.DangNhapAsync(vm.TenDangNhap!, vm.MatKhau!);
        if (!kq.ThanhCong)
        {
            ModelState.AddModelError(string.Empty, kq.ThongBao);
            vm.MatKhau = null;
            return View(vm);
        }
        return VeTrang(vm.ReturnUrl, "Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _taiKhoan.DangXuatAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel vm)
    {
        if (ModelState.IsValid)
        {
            var kq = await _taiKhoan.DoiMatKhauAsync(vm);
            if (kq.ThanhCong)
            {
                BaoThanhCong(kq.ThongBao);
                return RedirectToAction("Index", "Dashboard");
            }
            ThemLoi(kq);
        }
        return View(new DoiMatKhauViewModel());
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();
}
