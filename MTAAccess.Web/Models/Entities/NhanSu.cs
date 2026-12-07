namespace MTAAccess.Web.Models.Entities;

/// <summary>Bảng HOCVIEN: học viên đào tạo dài hạn (ma_hv, ma_capbac, ma_chucvu, ma_donvi, ten_hv).</summary>
public class HocVien
{
    /// <summary>ma_hv.</summary>
    public string MaHv { get; set; } = string.Empty;
    /// <summary>ten_hv.</summary>
    public string HoTen { get; set; } = string.Empty;
    /// <summary>ma_capbac.</summary>
    public byte MaCapBac { get; set; }
    /// <summary>ma_chucvu.</summary>
    public byte MaChucVu { get; set; }
    /// <summary>ma_donvi: lớp đang học.</summary>
    public string MaLop { get; set; } = string.Empty;

    public CapBac? CapBac { get; set; }
    public ChucVu? ChucVu { get; set; }
    public DonVi? Lop { get; set; }
}
