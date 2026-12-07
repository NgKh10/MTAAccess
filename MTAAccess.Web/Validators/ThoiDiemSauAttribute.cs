using System.ComponentModel.DataAnnotations;

namespace MTAAccess.Web.Validators;

/// <summary>Kiểm tra một thời điểm phải sau thời điểm khác trong cùng biểu mẫu (ví dụ thời gian về sau thời gian đi).</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ThoiDiemSauAttribute : ValidationAttribute
{
    public ThoiDiemSauAttribute(string truongTruoc)
    {
        TruongTruoc = truongTruoc;
        ErrorMessage = "{0} phải sau {1}.";
    }

    public string TruongTruoc { get; }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var p = context.ObjectType.GetProperty(TruongTruoc);
        if (value is not DateTime sau || p?.GetValue(context.ObjectInstance) is not DateTime truoc)
        {
            return ValidationResult.Success;
        }
        if (sau > truoc)
        {
            return ValidationResult.Success;
        }
        var ten = p.GetCustomAttributes(typeof(DisplayAttribute), false).OfType<DisplayAttribute>().FirstOrDefault()?.Name ?? TruongTruoc;
        return new ValidationResult(string.Format(ErrorMessageString, context.DisplayName, ten.ToLowerInvariant()), [context.MemberName!]);
    }
}
