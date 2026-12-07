using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.ViewModels;

namespace MTAAccess.Web.Services.Interfaces;

/// <summary>M05 Xét duyệt của Đại đội và M07 Phê duyệt các cấp: ghi quyết định theo thẩm quyền của loại ra ngoài.</summary>
public interface IXetDuyetService
{
    Task<XetDuyetIndexViewModel> TrangDaiDoiAsync(string tab, DateOnly? ngayDi);
    Task<PheDuyetIndexViewModel> TrangCacCapAsync(string tab);
    /// <summary>Ghi quyết định ở cấp của người dùng cho các đăng ký đang chờ cấp đó.</summary>
    Task<KetQua> QuyetDinhAsync(QuyetDinhViewModel vm, CapDonVi capYeuCau);
    Task<BanInDanhSachViewModel> BanInDaiDoiAsync(DateOnly ngayDi);
}

/// <summary>M06. Tổng hợp tranh thủ, thi ngoại ngữ (lập công văn) và theo dõi các đại đội của Tiểu đoàn.</summary>
public interface ITongHopService
{
    Task<TongHopIndexViewModel> TrangAsync(string tab, DateOnly? tuNgay, DateOnly? denNgay);
    Task<BanInDanhSachViewModel> BanInAsync(string tab);
    Task<BanInDanhSachViewModel?> DonNgoaiNguAsync(string maDk);
    Task<KetQua> LapCongVanAsync(LapCongVanViewModel vm);
    Task<BanInDanhSachViewModel?> CongVanAsync(string soCongVan);
}
