using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MTAAccess.Web.Extensions;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Services.Implementations;

/// <summary>
/// Lấy danh mục tỉnh, thành phố qua API khi được cấu hình (HeThong:ApiTinhThanh), nếu không có hoặc API lỗi thì dùng
/// danh sách dự phòng trong chương trình. Khu vực Bắc/Nam (để xét loại tranh thủ) luôn lấy theo danh sách dự phòng:
/// từ Huế trở ra là miền Bắc, từ Đà Nẵng trở vào là miền Nam.
/// </summary>
public sealed class TinhThanhService : ITinhThanhService
{
    public const string TenHttpClient = "api-tinh-thanh";
    private const string KhoaCache = "mta:tinh_thanh";

    /// <summary>34 tỉnh, thành phố sau sắp xếp đơn vị hành chính năm 2025 (mã theo danh mục đơn vị hành chính).</summary>
    public static readonly IReadOnlyList<TinhThanh> DuPhong =
    [
        new("01", "Hà Nội", KhuVuc.MienBac), new("04", "Cao Bằng", KhuVuc.MienBac), new("08", "Tuyên Quang", KhuVuc.MienBac),
        new("11", "Điện Biên", KhuVuc.MienBac), new("12", "Lai Châu", KhuVuc.MienBac), new("14", "Sơn La", KhuVuc.MienBac),
        new("15", "Lào Cai", KhuVuc.MienBac), new("19", "Thái Nguyên", KhuVuc.MienBac), new("20", "Lạng Sơn", KhuVuc.MienBac),
        new("22", "Quảng Ninh", KhuVuc.MienBac), new("24", "Bắc Ninh", KhuVuc.MienBac), new("25", "Phú Thọ", KhuVuc.MienBac),
        new("31", "Hải Phòng", KhuVuc.MienBac), new("33", "Hưng Yên", KhuVuc.MienBac), new("37", "Ninh Bình", KhuVuc.MienBac),
        new("38", "Thanh Hóa", KhuVuc.MienBac), new("40", "Nghệ An", KhuVuc.MienBac), new("42", "Hà Tĩnh", KhuVuc.MienBac),
        new("44", "Quảng Trị", KhuVuc.MienBac), new("46", "Huế", KhuVuc.MienBac),
        new("48", "Đà Nẵng", KhuVuc.MienNam), new("51", "Quảng Ngãi", KhuVuc.MienNam), new("52", "Gia Lai", KhuVuc.MienNam),
        new("56", "Khánh Hòa", KhuVuc.MienNam), new("66", "Đắk Lắk", KhuVuc.MienNam), new("68", "Lâm Đồng", KhuVuc.MienNam),
        new("75", "Đồng Nai", KhuVuc.MienNam), new("79", "Hồ Chí Minh", KhuVuc.MienNam), new("80", "Tây Ninh", KhuVuc.MienNam),
        new("82", "Đồng Tháp", KhuVuc.MienNam), new("86", "Vĩnh Long", KhuVuc.MienNam), new("91", "An Giang", KhuVuc.MienNam),
        new("92", "Cần Thơ", KhuVuc.MienNam), new("96", "Cà Mau", KhuVuc.MienNam)
    ];

    private readonly IHttpClientFactory _http;
    private readonly IMemoryCache _cache;
    private readonly CauHinhHeThong _cauHinh;
    private readonly ILogger<TinhThanhService> _log;

    public TinhThanhService(IHttpClientFactory http, IMemoryCache cache, IOptions<CauHinhHeThong> cauHinh, ILogger<TinhThanhService> log)
    {
        _http = http;
        _cache = cache;
        _cauHinh = cauHinh.Value;
        _log = log;
    }

    public async Task<IReadOnlyList<TinhThanh>> DanhSachAsync()
    {
        if (_cache.TryGetValue(KhoaCache, out IReadOnlyList<TinhThanh>? ds) && ds != null)
        {
            return ds;
        }
        ds = await TuApiAsync() ?? DuPhong;
        _cache.Set(KhoaCache, ds, TimeSpan.FromHours(6));
        return ds;
    }

    /// <summary>
    /// Khu vực của một địa điểm tranh thủ ghi dạng "Tỉnh, chi tiết" (TRANHTHU.diadiem_tt): lấy tỉnh ở đầu chuỗi,
    /// không khớp thì tìm tên tỉnh bất kỳ trong chuỗi; không tìm thấy coi là miền Bắc.
    /// </summary>
    public static KhuVuc KhuVucTheoDiaDiem(string? diaDiem)
    {
        if (string.IsNullOrWhiteSpace(diaDiem))
        {
            return KhuVuc.MienBac;
        }
        var dau = diaDiem.Split(',')[0].Trim();
        var t = DuPhong.FirstOrDefault(x => string.Equals(x.TenTinh, dau, StringComparison.OrdinalIgnoreCase))
                ?? DuPhong.OrderByDescending(x => x.TenTinh.Length).FirstOrDefault(x => diaDiem.Contains(x.TenTinh, StringComparison.OrdinalIgnoreCase));
        return t?.KhuVuc ?? KhuVuc.MienBac;
    }

    public async Task<TinhThanh?> TimAsync(string? maTinh) =>
        maTinh == null ? null : (await DanhSachAsync()).FirstOrDefault(t => t.MaTinh == maTinh);

    private async Task<IReadOnlyList<TinhThanh>?> TuApiAsync()
    {
        if (!Uri.TryCreate(_cauHinh.ApiTinhThanh, UriKind.Absolute, out var uri) || uri.Scheme is not ("https" or "http"))
        {
            return null;
        }
        try
        {
            using var doc = JsonDocument.Parse(await _http.CreateClient(TenHttpClient).GetStringAsync(uri));
            var kq = new List<TinhThanh>();
            foreach (var e in doc.RootElement.EnumerateArray())
            {
                var ma = Doc(e, "code", "ma", "ma_tinh")?.PadLeft(2, '0');
                var ten = Doc(e, "name", "ten", "ten_tinh");
                if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(ten) || ma.Length > 10)
                {
                    continue;
                }
                var kv = DuPhong.FirstOrDefault(t => t.MaTinh == ma)?.KhuVuc ?? KhuVuc.MienBac;
                kq.Add(new TinhThanh(ma, ten.Replace("Thành phố ", string.Empty).Replace("Tỉnh ", string.Empty).Trim(), kv));
            }
            return kq.Count > 0 ? kq.OrderBy(t => t.TenTinh).ToList() : null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidOperationException)
        {
            _log.LogWarning("Không gọi được API tỉnh thành ({Loi}), dùng danh sách dự phòng.", ex.GetType().Name);
            return null;
        }
    }

    private static string? Doc(JsonElement e, params string[] ten)
    {
        foreach (var t in ten)
        {
            if (e.TryGetProperty(t, out var v))
            {
                return v.ValueKind == JsonValueKind.Number ? v.GetRawText() : v.GetString();
            }
        }
        return null;
    }
}
