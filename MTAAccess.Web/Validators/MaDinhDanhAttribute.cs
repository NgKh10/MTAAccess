using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MTAAccess.Web.Validators;

/// <summary>Mã định danh (mã đơn vị, mã học viên, mã lỗi...): chữ không dấu, số, dấu gạch dưới hoặc gạch ngang.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed partial class MaDinhDanhAttribute : ValidationAttribute
{
    public MaDinhDanhAttribute()
    {
        ErrorMessage = "{0} chỉ gồm chữ không dấu, chữ số, dấu gạch dưới hoặc gạch ngang.";
    }

    public override bool IsValid(object? value) => value is not string s || s.Length == 0 || MaRegex().IsMatch(s);

    [GeneratedRegex("^[A-Za-z0-9_-]+$")]
    private static partial Regex MaRegex();
}

/// <summary>Tên đăng nhập 3–30 ký tự: chữ thường không dấu, số, dấu chấm, gạch dưới.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed partial class TenDangNhapAttribute : ValidationAttribute
{
    public TenDangNhapAttribute()
    {
        ErrorMessage = "Tên đăng nhập 3-30 ký tự, chỉ gồm chữ thường không dấu, số, dấu chấm, gạch dưới.";
    }

    public override bool IsValid(object? value) => value is not string s || s.Length == 0 || TenRegex().IsMatch(s);

    [GeneratedRegex("^[a-z0-9._]{3,30}$")]
    private static partial Regex TenRegex();
}

/// <summary>Mật khẩu tối thiểu 6 ký tự, có cả chữ và số.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MatKhauManhAttribute : ValidationAttribute
{
    public MatKhauManhAttribute()
    {
        ErrorMessage = "Mật khẩu tối thiểu 6 ký tự, có cả chữ và số.";
    }

    public override bool IsValid(object? value) =>
        value is not string s || s.Length == 0 || (s.Length >= 6 && s.Any(char.IsLetter) && s.Any(char.IsDigit));
}
