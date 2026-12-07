namespace MTAAccess.Web.Helpers;

/// <summary>Dữ liệu cho partial _Tabs.</summary>
public sealed record TabInfo(string Hien, IReadOnlyList<(string Ma, string Ten)> Cac, string Action = "Index", IDictionary<string, string?>? ThamSoThem = null)
{
    public IDictionary<string, string?> ThamSo => ThamSoThem ?? new Dictionary<string, string?>();
}
