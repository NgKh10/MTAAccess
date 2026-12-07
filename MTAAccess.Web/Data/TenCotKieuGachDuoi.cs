using System.Text;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MTAAccess.Web.Data;

/// <summary>
/// Quy ước đặt tên cột theo mục 3.2.3 a của báo cáo: viết thường, không dấu, nối bằng dấu gạch dưới.
/// Thuộc tính C# đặt theo PascalCase của đúng tên trường (MaDvCha → ma_dv_cha), cột nào đã đặt tên rõ trong cấu hình thì giữ nguyên.
/// </summary>
public static class TenCotKieuGachDuoi
{
    public static void ApDung(ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            if (entity.ClrType.Namespace != typeof(DonVi).Namespace)
            {
                continue;
            }
            foreach (var property in entity.GetProperties())
            {
                if (property.FindAnnotation(RelationalAnnotationNames.ColumnName) is null)
                {
                    property.SetColumnName(Doi(property.Name));
                }
            }
        }
    }

    public static string Doi(string ten)
    {
        var sb = new StringBuilder(ten.Length + 8);
        for (var i = 0; i < ten.Length; i++)
        {
            var c = ten[i];
            if (char.IsUpper(c) && i > 0)
            {
                sb.Append('_');
            }
            sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}
