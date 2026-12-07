namespace MTAAccess.Web.Models.Entities;

/// <summary>Bảng DONVI: đơn vị (lớp, đại đội, tiểu đoàn, Học viện, vệ binh) theo cây tổ chức.</summary>
public class DonVi
{
    /// <summary>ma_donvi.</summary>
    public string MaDv { get; set; } = string.Empty;
    /// <summary>ten_donvi.</summary>
    public string TenDv { get; set; } = string.Empty;
    /// <summary>cap_donvi.</summary>
    public CapDonVi CapDv { get; set; }
    /// <summary>donvi_captren.</summary>
    public string? MaDvCha { get; set; }

    public DonVi? DonViCha { get; set; }
    public ICollection<DonVi> DonViCon { get; set; } = new List<DonVi>();
    public ICollection<HocVien> HocViens { get; set; } = new List<HocVien>();
}
