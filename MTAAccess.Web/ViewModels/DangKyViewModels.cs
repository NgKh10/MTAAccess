using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Validators;

namespace MTAAccess.Web.ViewModels;

/// <summary>M04. Đơn ra ngoài, tranh thủ của lớp: tab "nhap" (đơn đang lập, chưa gửi) và tab "gui" (đã gửi đại đội).</summary>
public sealed class DanhSachDeNghiIndexViewModel
{
    public string MaLop { get; init; } = string.Empty;
    public string TenLop { get; init; } = string.Empty;
    public string TenDaiDoi { get; init; } = string.Empty;
    public int QuanSoLop { get; init; }
    /// <summary>Chỉ tiêu ra ngoài hôm nay của lớp (FLOOR quân số × tỷ lệ vé theo năm học).</summary>
    public ChiTieuVe? ChiTieu { get; init; }
    public IReadOnlyList<SelectListItem> CacLop { get; init; } = Array.Empty<SelectListItem>();
    public string Tab { get; init; } = "nhap";
    public int SoNhap { get; init; }
    public int SoDaGui { get; init; }
    public IReadOnlyList<DangKyInfo> DangKys { get; init; } = Array.Empty<DangKyInfo>();
    public bool DuocSua { get; init; }
}

/// <summary>M04. Biểu mẫu thêm, sửa một đơn nháp (RANGOAI hoặc TRANHTHU).</summary>
public sealed class DangKyFormViewModel
{
    /// <summary>Khóa đơn đang sửa (R{ma_rangoai} hoặc T{so_giaynp}); rỗng khi thêm mới.</summary>
    public string? MaDk { get; set; }

    [Display(Name = "Học viên")]
    [Required(ErrorMessage = "Chưa chọn học viên.")]
    public string? MaHv { get; set; }

    /// <summary>NGAY_NGHI, GIO_NGHI hoặc TT (tranh thủ; miền Bắc, Nam xác định theo tỉnh đến).</summary>
    [Display(Name = "Loại ra ngoài")]
    [Required(ErrorMessage = "Chưa chọn loại ra ngoài.")]
    public string LoaiChon { get; set; } = MaLoaiRaNgoai.NgayNghi;

    /// <summary>Tỉnh, thành về (chỉ với tranh thủ).</summary>
    [Display(Name = "Tỉnh, thành về")]
    public string? MaTinh { get; set; }

    [Display(Name = "Nơi đến")]
    [Required(ErrorMessage = "Chưa nhập nơi đến.")]
    [StringLength(150, ErrorMessage = "Nơi đến tối đa 150 ký tự.")]
    public string? NoiDen { get; set; }

    [Display(Name = "Thời gian đi")]
    [Required(ErrorMessage = "Chưa nhập thời gian đi.")]
    [DataType(DataType.DateTime)]
    public DateTime? TgDi { get; set; }

    [Display(Name = "Thời gian về")]
    [Required(ErrorMessage = "Chưa nhập thời gian về.")]
    [DataType(DataType.DateTime)]
    [ThoiDiemSau(nameof(TgDi))]
    public DateTime? TgVe { get; set; }

    [Display(Name = "Lý do")]
    [Required(ErrorMessage = "Chưa nhập lý do.")]
    [StringLength(500, ErrorMessage = "Lý do tối đa 500 ký tự.")]
    public string? LyDo { get; set; }

    /// <summary>Người dùng đã đọc cảnh báo và vẫn muốn ghi nhận.</summary>
    public bool XacNhanCanhBao { get; set; }

    public IReadOnlyList<SelectListItem> CacHocVien { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CacLoai { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> CacTinh { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<string> CanhBao { get; set; } = Array.Empty<string>();
    public string TenLop { get; set; } = string.Empty;
    /// <summary>Dữ liệu cho dòng gợi ý (cấp duyệt, khung giờ) phía trình duyệt.</summary>
    public object? GoiY { get; set; }
}

/// <summary>Chi tiết một đơn và quá trình xử lý (dùng ở nhiều mô đun).</summary>
public sealed class ChiTietDangKyViewModel
{
    public required DangKyInfo Info { get; init; }
    public string TenLop { get; init; } = string.Empty;
    public string TenDaiDoi { get; init; } = string.Empty;
    public IReadOnlyList<(DateTime Tg, string NoiDung, bool Tot)> QuaTrinh { get; init; } = Array.Empty<(DateTime, string, bool)>();
}
