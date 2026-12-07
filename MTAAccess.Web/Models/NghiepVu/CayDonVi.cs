namespace MTAAccess.Web.Models.NghiepVu;

/// <summary>Ảnh chụp cây tổ chức đơn vị để tra cứu cấp trên, cấp dưới nhanh trong bộ nhớ.</summary>
public sealed class CayDonVi
{
    private readonly Dictionary<string, DonVi> _theoMa;

    public CayDonVi(IEnumerable<DonVi> donVis)
    {
        _theoMa = donVis.ToDictionary(d => d.MaDv);
    }

    public IEnumerable<DonVi> TatCa => _theoMa.Values;

    public DonVi? Tim(string? ma) => ma != null && _theoMa.TryGetValue(ma, out var d) ? d : null;

    public string Ten(string? ma) => Tim(ma)?.TenDv ?? string.Empty;

    /// <summary>Đơn vị <paramref name="ma"/> có nằm trong (hoặc là) đơn vị <paramref name="goc"/> không.</summary>
    public bool ThuocVe(string? ma, string? goc)
    {
        if (goc == null)
        {
            return false;
        }
        var guard = 0;
        for (var d = Tim(ma); d != null && guard++ < 20; d = Tim(d.MaDvCha))
        {
            if (d.MaDv == goc)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Đơn vị cấp <paramref name="cap"/> chứa đơn vị đã cho (ví dụ đại đội của một lớp).</summary>
    public DonVi? CapTren(string? ma, CapDonVi cap)
    {
        var d = Tim(ma);
        var guard = 0;
        while (d != null && d.CapDv < cap && guard++ < 20)
        {
            d = Tim(d.MaDvCha);
        }
        return d != null && d.CapDv == cap ? d : null;
    }

    public DonVi? DaiDoiCua(string maLop) => CapTren(maLop, CapDonVi.DaiDoi);

    public string TenDaiDoi(string maLop) => DaiDoiCua(maLop)?.TenDv ?? string.Empty;

    /// <summary>Tên tiểu đoàn chứa đơn vị đã cho (lớp hoặc đại đội).</summary>
    public string TenTieuDoan(string? ma) => CapTren(ma, CapDonVi.TieuDoan)?.TenDv ?? string.Empty;

    public IReadOnlyList<DonVi> LopCua(string maDaiDoi) =>
        _theoMa.Values.Where(d => d.CapDv == CapDonVi.Lop && d.MaDvCha == maDaiDoi).OrderBy(d => d.MaDv).ToList();

    /// <summary>Các đại đội có lớp trực thuộc.</summary>
    public IReadOnlyList<DonVi> CacDaiDoi() =>
        _theoMa.Values.Where(d => d.CapDv == CapDonVi.DaiDoi && LopCua(d.MaDv).Count > 0).OrderBy(d => d.MaDv).ToList();

    /// <summary>Tất cả các lớp nằm trong đơn vị gốc.</summary>
    public IReadOnlyList<string> LopTrong(string goc) =>
        _theoMa.Values.Where(d => d.CapDv == CapDonVi.Lop && ThuocVe(d.MaDv, goc)).Select(d => d.MaDv).OrderBy(x => x).ToList();
}
