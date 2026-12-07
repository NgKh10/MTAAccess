using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MTAAccess.Web.Helpers;

/// <summary>Các ô hiển thị lặp lại trên nhiều màn hình. Nội dung luôn được mã hóa HTML (chống XSS).</summary>
public static class MtaHtml
{
    /// <summary>Họ tên học viên (liên kết tới hồ sơ ra vào) và dòng phụ mã - lớp.</summary>
    public static IHtmlContent HocVien(this IHtmlHelper html, HocVien hv, string? tenLop = null, bool coDonVi = true)
    {
        var b = new HtmlContentBuilder();
        b.AppendHtml(html.ActionLink(hv.HoTen, "HoSo", "LichSu", new { maHv = hv.MaHv }, null));
        if (coDonVi)
        {
            b.AppendHtml("<div class=\"muted\">");
            b.Append(hv.MaHv + (string.IsNullOrEmpty(tenLop) ? string.Empty : " - " + tenLop));
            b.AppendHtml("</div>");
        }
        return b;
    }

    /// <summary>Trạng thái đăng ký kèm màu.</summary>
    public static IHtmlContent TrangThai(this IHtmlHelper html, DangKyInfo i) => Span(i.Css, i.VanBan);

    public static IHtmlContent Span(string? css, string text)
    {
        var b = new HtmlContentBuilder();
        b.AppendHtml(string.IsNullOrEmpty(css) ? "<span>" : $"<span class=\"{css}\">");
        b.Append(text);
        b.AppendHtml("</span>");
        return b;
    }

    /// <summary>Thời gian đi và giờ về của một đăng ký.</summary>
    public static IHtmlContent ThoiGianDk(this IHtmlHelper html, DangKy dk)
    {
        var b = new HtmlContentBuilder();
        b.Append(ThoiGian.NgayGio(dk.TgDi));
        b.AppendHtml("<br><span class=\"muted\">");
        b.Append("đến " + ThoiGian.DenLuc(dk.TgDi, dk.TgVe));
        b.AppendHtml("</span>");
        return b;
    }
}
