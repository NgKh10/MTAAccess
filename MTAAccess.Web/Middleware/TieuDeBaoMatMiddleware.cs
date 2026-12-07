namespace MTAAccess.Web.Middleware;

/// <summary>
/// Thêm các tiêu đề HTTP bảo mật: chặn nhúng khung, chặn đoán kiểu nội dung, chính sách nội dung (CSP)
/// chỉ cho phép tài nguyên cùng nguồn (không dùng CDN), không gửi Referer ra ngoài, không lưu đệm trang có dữ liệu.
/// </summary>
public sealed class TieuDeBaoMatMiddleware
{
    private const string Csp = "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; " +
                               "font-src 'self'; connect-src 'self'; form-action 'self'; frame-ancestors 'none'; base-uri 'self'; object-src 'none'";

    private readonly RequestDelegate _next;

    public TieuDeBaoMatMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task Invoke(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var h = context.Response.Headers;
            h["X-Content-Type-Options"] = "nosniff";
            h["X-Frame-Options"] = "DENY";
            h["Referrer-Policy"] = "no-referrer";
            h["Content-Security-Policy"] = Csp;
            h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            if (context.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true)
            {
                h["Cache-Control"] = "no-store";
            }
            return Task.CompletedTask;
        });
        return _next(context);
    }
}
