namespace MTAAccess.Web.Helpers;

/// <summary>Một trang của danh sách có phân trang.</summary>
public sealed class TrangDuLieu<T>
{
    public TrangDuLieu(IReadOnlyList<T> muc, int trang, int coTrang, int tongSo)
    {
        Muc = muc;
        Trang = trang;
        CoTrang = coTrang;
        TongSo = tongSo;
    }

    public IReadOnlyList<T> Muc { get; }
    public int Trang { get; }
    public int CoTrang { get; }
    public int TongSo { get; }
    public int SoTrang => CoTrang <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TongSo / (double)CoTrang));

    public static TrangDuLieu<T> Tao(IEnumerable<T> nguon, int trang, int coTrang)
    {
        var list = nguon as IReadOnlyList<T> ?? nguon.ToList();
        coTrang = Math.Clamp(coTrang, 5, 500);
        var soTrang = Math.Max(1, (int)Math.Ceiling(list.Count / (double)coTrang));
        trang = Math.Clamp(trang, 1, soTrang);
        return new TrangDuLieu<T>(list.Skip((trang - 1) * coTrang).Take(coTrang).ToList(), trang, coTrang, list.Count);
    }
}

/// <summary>Thông tin phân trang truyền cho partial _Pagination (không phụ thuộc kiểu phần tử).</summary>
public sealed record PhanTrangInfo(int Trang, int SoTrang, int TongSo, string Action, IDictionary<string, string?> ThamSo)
{
    public static PhanTrangInfo Tu<T>(TrangDuLieu<T> t, string action, object? thamSo = null)
    {
        var d = new Dictionary<string, string?>();
        if (thamSo != null)
        {
            foreach (var p in thamSo.GetType().GetProperties())
            {
                var v = p.GetValue(thamSo);
                if (v != null)
                {
                    d[p.Name] = v is DateOnly dt ? dt.ToString("yyyy-MM-dd") : Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture);
                }
            }
        }
        return new PhanTrangInfo(t.Trang, t.SoTrang, t.TongSo, action, d);
    }
}
