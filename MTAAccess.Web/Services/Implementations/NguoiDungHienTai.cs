using System.Globalization;
using System.Security.Claims;
using MTAAccess.Web.Authorization;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Services.Implementations;

public sealed class NguoiDungHienTai : INguoiDungHienTai
{
    private readonly IHttpContextAccessor _http;

    public NguoiDungHienTai(IHttpContextAccessor http)
    {
        _http = http;
    }

    private ClaimsPrincipal? User => _http.HttpContext?.User;
    private string Claim(string type) => User?.FindFirstValue(type) ?? string.Empty;

    public bool DaDangNhap => User?.Identity?.IsAuthenticated == true;
    public int MaNd => DaDangNhap && int.TryParse(Claim(ClaimTypes.NameIdentifier), out var m) ? m : 0;
    public string TenDangNhap => DaDangNhap ? Claim(ClaimTypes.Name) : string.Empty;
    public NhomQuyenMa NhomQuyen => byte.TryParse(Claim(MtaClaims.NhomQuyen), out var n) ? (NhomQuyenMa)n : 0;
    public string TenNhom => Claim(MtaClaims.TenNhom);
    public string MaDonVi => Claim(MtaClaims.MaDonVi);
    public string TenDonVi => Claim(MtaClaims.TenDonVi);
    public long? MaLsdn => long.TryParse(Claim(MtaClaims.MaLsdn), out var l) ? l : null;
    public bool LaLop => NhomQuyen == NhomQuyenMa.Lop;

    public DateTime? DangNhapLuc =>
        DateTime.TryParse(Claim(MtaClaims.DangNhapLuc), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var t) ? t : null;

    public CapDonVi? CapDuyet => NhomQuyen switch
    {
        NhomQuyenMa.DaiDoi => CapDonVi.DaiDoi,
        NhomQuyenMa.TieuDoan => CapDonVi.TieuDoan,
        NhomQuyenMa.HocVien => CapDonVi.HocVien,
        _ => null
    };
}
