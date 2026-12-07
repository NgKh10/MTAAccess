using System.Text;

namespace MTAAccess.Web.Helpers;

/// <summary>Tạo tệp CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt).</summary>
public static class TepCsv
{
    public static byte[] Tao(IEnumerable<string> tieuDe, IEnumerable<IEnumerable<object?>> dong)
    {
        var sb = new StringBuilder();
        sb.Append(string.Join(',', tieuDe.Select(BaoGia))).Append("\r\n");
        foreach (var d in dong)
        {
            sb.Append(string.Join(',', d.Select(v => BaoGia(Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture))))).Append("\r\n");
        }
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public static string BaoGia(string? v)
    {
        v ??= string.Empty;
        // Chặn công thức bảng tính (CSV injection) khi mở bằng Excel.
        if (v.Length > 0 && "=+-@".Contains(v[0]) && !double.TryParse(v, out _))
        {
            v = "'" + v;
        }
        return v.IndexOfAny([',', '"', '\n', '\r', ';']) >= 0 ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;
    }
}
