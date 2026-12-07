using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M04. Lớp lập đơn ra ngoài (RANGOAI), tranh thủ (TRANHTHU), kiểm tra điều kiện và gửi Đại đội.</summary>
public interface IDangKyService
{
    Task<DanhSachDeNghiIndexViewModel?> TrangDanhSachAsync(string? maLop, string? tab);
    Task<KetQua> GuiDanhSachAsync();
    Task<DangKyFormViewModel?> FormAsync(string? maDk);
    Task NapLuaChonAsync(DangKyFormViewModel vm);
    Task<KetQua<string>> LuuAsync(DangKyFormViewModel vm);
    Task<KetQua> XoaAsync(string maDk);
    Task<ChiTietDangKyViewModel?> ChiTietAsync(string maDk);
}
