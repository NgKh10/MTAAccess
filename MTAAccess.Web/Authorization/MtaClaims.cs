namespace MTAAccess.Web.Authorization;

/// <summary>Các claim do hệ thống thêm vào phiên đăng nhập.</summary>
public static class MtaClaims
{
    public const string NhomQuyen = "mta:ma_nhom";
    public const string TenNhom = "mta:ten_nhom";
    public const string MaDonVi = "mta:ma_donvi";
    public const string TenDonVi = "mta:ten_donvi";
    public const string MaLsdn = "mta:ma_lsdn";
    public const string DangNhapLuc = "mta:dang_nhap_luc";
}
