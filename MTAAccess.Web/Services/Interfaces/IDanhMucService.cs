using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M02. Quản lý danh mục: đơn vị, cấp bậc, chức vụ; xem quy định (khung giờ, tỷ lệ vé) đọc từ cấu hình.</summary>
public interface IDanhMucService
{
    Task<DanhMucIndexViewModel> TrangAsync(string tab);
    Task<DonViIndexViewModel> DonViAsync();
    Task<DonViFormViewModel?> FormDonViAsync(string? maDv);
    Task NapLuaChonDonViAsync(DonViFormViewModel vm);
    Task<KetQua> LuuDonViAsync(DonViFormViewModel vm);
    Task<KetQua> XoaDonViAsync(string maDv);
    Task<DanhMucTenFormViewModel?> FormTenAsync(string loai, byte? ma);
    Task<KetQua> LuuTenAsync(DanhMucTenFormViewModel vm);
    Task<KetQua> XoaTenAsync(string loai, byte ma);
}

/// <summary>M03. Quản lý học viên (HOCVIEN).</summary>
public interface INhanSuService
{
    Task<HocVienIndexViewModel> HocVienAsync(NhanSuLocViewModel loc);
    Task<HocVienFormViewModel?> FormHocVienAsync(string? maHv);
    Task NapLuaChonAsync(HocVienFormViewModel vm);
    Task<KetQua> LuuHocVienAsync(HocVienFormViewModel vm);
    Task<KetQua> XoaHocVienAsync(string maHv);
}
