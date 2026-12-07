namespace MTAAccess.Web.Models.Enums;

/// <summary>
/// Mã loại nghiệp vụ của một đơn (không phải bảng): suy ra từ bảng lưu đơn, RANGOAI.loai_rangoai và tỉnh trong TRANHTHU.diadiem_tt.
/// Dùng cho giao diện, lọc, báo cáo và số cấp duyệt.
/// </summary>
public static class MaLoaiRaNgoai
{
    public const string NgayNghi = "NGAY_NGHI";
    public const string GioNghi = "GIO_NGHI";
    public const string TranhThuBac = "TT_BAC";
    public const string TranhThuNam = "TT_NAM";
    public const string NgoaiNgu = "NGOAI_NGU";

    public static bool LaTranhThu(string maLoai) => maLoai.StartsWith("TT_", StringComparison.Ordinal);

    /// <summary>Loại dùng vé ra vào của đại đội (ra ngoài và tranh thủ). Thi ngoại ngữ đi bằng công văn.</summary>
    public static bool DungVe(string maLoai) => maLoai != NgoaiNgu;

    public static bool TrongNgay(string maLoai) => maLoai is NgayNghi or GioNghi or NgoaiNgu;
}

/// <summary>Tên vi phạm hệ thống tự ghi hoặc gợi ý (VIPHAM.ten_vipham).</summary>
public static class TenViPham
{
    public const string VeMuon = "Về muộn";
    public const string LeTiet = "Lễ tiết, tác phong";
    public const string DoDung = "Mang đồ dùng không được phép";
    public const string GiayTo = "Sai giấy tờ";
    public const string KhongCoTrongDanhSach = "Ra cổng không có trong danh sách";
}

/// <summary>Khóa tham số quy tắc của mô đun hỗ trợ ra quyết định (cấu hình QuyDinh:ThamSo).</summary>
public static class MaThamSo
{
    public const string SoViPham30Ngay = "so_vi_pham_30_ngay";
    public const string SoLanVeMuon60Ngay = "so_lan_ve_muon_60_ngay";
    public const string TonGiayToiThieu = "ton_giay_toi_thieu";
    public const string TyLeVeMuonCanhBao = "ty_le_ve_muon_canh_bao";
    public const string TuDongSaoLuu = "tu_dong_sao_luu";
}

/// <summary>Mã 15 mô đun chương trình, dùng làm QUYEN.ma_quyen (quyền xem; thêm C là quyền cập nhật).</summary>
public static class MaMoDun
{
    public const string TrangLamViec = "HOME";
    public const string M01 = "M01";
    public const string M02 = "M02";
    public const string M03 = "M03";
    public const string M04 = "M04";
    public const string M05 = "M05";
    public const string M06 = "M06";
    public const string M07 = "M07";
    public const string M08 = "M08";
    public const string M09 = "M09";
    public const string M10 = "M10";
    public const string M11 = "M11";
    public const string M12 = "M12";
    public const string M13 = "M13";
    public const string M14 = "M14";
    public const string M15 = "M15";
}
