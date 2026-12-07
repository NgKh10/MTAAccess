using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MTAAccess.Web.Helpers;

namespace MTAAccess.Web.Filters;

/// <summary>
/// Lỗi ràng buộc CSDL hoặc xung đột cập nhật khi ghi dữ liệu: ghi log chi tiết phía máy chủ,
/// chỉ báo cho người dùng thông điệp chung (không lộ câu lệnh SQL, chuỗi kết nối hay stack trace).
/// </summary>
public sealed class GhiLoiNghiepVuFilter : IExceptionFilter
{
    private readonly ILogger<GhiLoiNghiepVuFilter> _log;
    private readonly ITempDataDictionaryFactory _tempData;

    public GhiLoiNghiepVuFilter(ILogger<GhiLoiNghiepVuFilter> log, ITempDataDictionaryFactory tempData)
    {
        _log = log;
        _tempData = tempData;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not DbUpdateException ex)
        {
            return;
        }
        _log.LogError(ex, "Lỗi ghi dữ liệu tại {Duong}", context.HttpContext.Request.Path);
        var thongBao = ex is DbUpdateConcurrencyException
            ? "Dữ liệu vừa được người khác thay đổi. Vui lòng tải lại trang và thực hiện lại."
            : "Không lưu được dữ liệu do vi phạm ràng buộc toàn vẹn (trùng mã hoặc đang được tham chiếu).";
        ThongBao.Dat(_tempData.GetTempData(context.HttpContext), LoaiThongBao.Loi, thongBao);
        var req = context.HttpContext.Request;
        var quayLai = req.Headers.Referer.ToString();
        context.Result = Uri.TryCreate(quayLai, UriKind.Absolute, out var u) && u.Host == req.Host.Host
            ? new RedirectResult(u.PathAndQuery)
            : new RedirectToActionResult("Index", "Dashboard", null);
        context.ExceptionHandled = true;
    }
}
