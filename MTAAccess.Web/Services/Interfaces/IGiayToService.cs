using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M08. Vé ra vào của đại đội: phát vé, xác nhận có mặt và thu vé, báo mất, định mức vé, in giấy tranh thủ.</summary>
public interface IGiayToService
{
    Task<CapGiayIndexViewModel> TrangAsync(string tab);
    Task<KetQua> CapVeAsync(string maDk, string? soGiay);
    Task<KetQua> XacNhanCoMatAsync(string maDk);
    Task<KetQua> ThuHoiAsync(int maCap, bool xacNhanChuaRa);
    Task<BaoMatGiayViewModel?> FormBaoMatAsync(string soGiay);
    Task<KetQua> BaoMatAsync(BaoMatGiayViewModel vm);
    Task<KetQua> TimThayAsync(string soGiay);
    Task<KhoGiayViewModel> KhoAsync(string? maDv);
    Task<KetQua> BoSungVeAsync(string maDv);
    Task<GiayNghiPhepViewModel?> GiayTranhThuAsync(string maDk);
}

/// <summary>M09. Quản lý kết quả ra vào tại cổng.</summary>
public interface IRaVaoService
{
    Task<CongIndexViewModel> TrangAsync(string? ma);
    Task<KetQuaKiemTraCong?> KiemTraAsync(string? ma);
    Task<KetQua> GhiLuotAsync(GhiLuotViewModel vm);
}
