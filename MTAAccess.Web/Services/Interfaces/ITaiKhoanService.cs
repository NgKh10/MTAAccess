using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M01. Đăng nhập, tài khoản và phân quyền (ASP.NET Core Identity trên bảng NGUOIDUNG, lịch sử đăng nhập LSDANGNHAP).</summary>
public interface ITaiKhoanService
{
    Task<KetQua> DangNhapAsync(string tenDangNhap, string matKhau);
    Task DangXuatAsync();
    Task<KetQua> DoiMatKhauAsync(DoiMatKhauViewModel vm);
    Task<TaiKhoanIndexViewModel> DanhSachAsync();
    Task<TaiKhoanFormViewModel?> FormAsync(int? maTk);
    Task NapLuaChonAsync(TaiKhoanFormViewModel vm);
    Task<KetQua> LuuAsync(TaiKhoanFormViewModel vm);
    Task<DatLaiMatKhauViewModel?> DatLaiMatKhauFormAsync(int maTk);
    Task<KetQua> DatLaiMatKhauAsync(DatLaiMatKhauViewModel vm);
    Task<KetQua> KhoaAsync(int maTk, bool khoa);
    Task<PhanQuyenViewModel> PhanQuyenAsync();
    Task<KetQua> LuuPhanQuyenAsync(IDictionary<string, string?> quyen);
}

/// <summary>M15. Sao lưu và phục hồi toàn bộ dữ liệu (tệp JSON có mã băm SHA-256).</summary>
public interface ISaoLuuService
{
    IReadOnlyList<BanSaoLuu> DanhSach();
    Task<SaoLuuIndexViewModel> TrangAsync();
    Task<KetQua<BanSaoLuu>> TaoAsync(string? ghiChu, bool tuDong = false);
    Task TuDongSaoLuuNeuCanAsync();
    Task<KetQua> DatTuDongAsync(bool bat);
    (byte[] Noi, string TenTep)? TaiVe(int so);
    Task<(byte[] Noi, string TenTep)> XuatHienTaiAsync();
    Task<KetQua> XoaAsync(int so);
    Task<KetQua> PhucHoiAsync(int so, string lyDo);
    Task<KetQua> PhucHoiTuTepAsync(Stream tep, string tenTep, string lyDo);
    Task<KetQua> KhoiPhucDuLieuMauAsync(string lyDo);
}
