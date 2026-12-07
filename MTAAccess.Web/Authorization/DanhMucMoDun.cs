namespace MTAAccess.Web.Authorization;

/// <summary>Một mục chức năng trên thanh menu.</summary>
public sealed record MoDun(string Ma, string? Nhom, string TenMenu, string TieuDe, string Controller);

/// <summary>Danh sách 15 mô đun theo thứ tự và nhóm hiển thị đã thống nhất trên giao diện.</summary>
public static class DanhMucMoDun
{
    public static readonly IReadOnlyList<MoDun> TatCa =
    [
        new(MaMoDun.TrangLamViec, null, "Trang làm việc", "Trang làm việc", "Dashboard"),
        new(MaMoDun.M04, "Nghiệp vụ ra vào", "Đăng ký ra ngoài", "Quản lý đăng ký", "DanhSachDeNghi"),
        new(MaMoDun.M05, "Nghiệp vụ ra vào", "Xét duyệt của Đại đội", "Quản lý xét duyệt của Đại đội", "XetDuyet"),
        new(MaMoDun.M06, "Nghiệp vụ ra vào", "Tổng hợp của Tiểu đoàn", "Quản lý tổng hợp của Tiểu đoàn", "TongHop"),
        new(MaMoDun.M07, "Nghiệp vụ ra vào", "Phê duyệt các cấp", "Quản lý phê duyệt các cấp", "PheDuyet"),
        new(MaMoDun.M08, "Nghiệp vụ ra vào", "Giấy tờ ra vào", "Quản lý giấy tờ", "CapGiay"),
        new(MaMoDun.M09, "Nghiệp vụ ra vào", "Ra vào cổng", "Quản lý kết quả ra vào", "LuotRaVao"),
        new(MaMoDun.M10, "Nghiệp vụ ra vào", "Lịch sử ra vào", "Quản lý lịch sử", "LichSu"),
        new(MaMoDun.M11, "Nghiệp vụ ra vào", "Vi phạm và sai lệch", "Quản lý vi phạm và sai lệch", "ViPham"),
        new(MaMoDun.M12, "Tổng hợp", "Thống kê, báo cáo", "Thống kê, báo cáo", "BaoCao"),
        new(MaMoDun.M13, "Tổng hợp", "Hỗ trợ ra quyết định", "Hỗ trợ ra quyết định", "DieuHanh"),
        new(MaMoDun.M03, "Dữ liệu nền", "Học viên", "Quản lý học viên", "HocVien"),
        new(MaMoDun.M02, "Dữ liệu nền", "Danh mục", "Quản lý danh mục", "DonVi"),
        new(MaMoDun.M01, "Quản trị hệ thống", "Tài khoản, phân quyền", "Tài khoản và phân quyền", "TaiKhoan"),
        new(MaMoDun.M14, "Quản trị hệ thống", "Nhật ký hệ thống", "Nhật ký hệ thống", "NhatKy"),
        new(MaMoDun.M15, "Quản trị hệ thống", "Sao lưu, phục hồi", "Sao lưu và phục hồi", "SaoLuu")
    ];

    public static MoDun? Tim(string? ma) => TatCa.FirstOrDefault(m => m.Ma == ma);
}
