using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MTAAccess.Web.Controllers;

/// <summary>Trang lỗi chung: không hiển thị chi tiết ngoại lệ, chuỗi kết nối hay đường dẫn mã nguồn.</summary>
[AllowAnonymous]
[Route("Loi")]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class LoiController : Controller
{
    private readonly ILogger<LoiController> _log;

    public LoiController(ILogger<LoiController> log)
    {
        _log = log;
    }

    [Route("{ma:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Index(int ma)
    {
        if (ma == 500)
        {
            var loi = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            if (loi != null)
            {
                _log.LogError(loi.Error, "Lỗi chưa xử lý tại {Duong}", loi.Path);
            }
        }
        Response.StatusCode = ma is >= 400 and < 600 ? ma : 500;
        ViewData["Title"] = ma switch
        {
            400 => "Yêu cầu không hợp lệ",
            403 => "Không có quyền truy cập",
            404 => "Không tìm thấy trang",
            _ => "Có lỗi xảy ra"
        };
        ViewData["NoiDung"] = ma switch
        {
            400 => "Yêu cầu không hợp lệ hoặc phiên làm việc đã hết hạn (mã chống giả mạo không khớp). Vui lòng tải lại trang và thực hiện lại.",
            403 => "Tài khoản của đồng chí không được cấp quyền thực hiện chức năng này.",
            404 => "Trang hoặc bản ghi được yêu cầu không tồn tại hoặc không thuộc phạm vi quản lý của đồng chí.",
            _ => "Hệ thống gặp lỗi khi xử lý yêu cầu. Lỗi đã được ghi lại để quản trị viên kiểm tra."
        };
        return View("~/Views/Loi/Index.cshtml");
    }
}
