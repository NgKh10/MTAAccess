using System.Text.Json.Serialization.Metadata;

namespace MTAAccess.Web.Helpers;

/// <summary>
/// Khi tuần tự hóa thực thể ra JSON (nhật ký, sao lưu) chỉ lấy các cột dữ liệu,
/// bỏ qua thuộc tính điều hướng và trường nhạy cảm của tài khoản.
/// </summary>
public static class BoQuaDieuHuong
{
    private static readonly HashSet<string> NhayCam = ["PasswordHash", "SecurityStamp", "ConcurrencyStamp"];

    public static readonly IJsonTypeInfoResolver Resolver = TaoResolver(boQuaNhayCam: true);

    /// <summary>Dùng cho sao lưu: giữ mã băm mật khẩu để phục hồi được tài khoản.</summary>
    public static readonly IJsonTypeInfoResolver ResolverSaoLuu = TaoResolver(boQuaNhayCam: false);

    private static IJsonTypeInfoResolver TaoResolver(bool boQuaNhayCam) => new DefaultJsonTypeInfoResolver
    {
        Modifiers =
        {
            ti =>
            {
                if (ti.Kind != JsonTypeInfoKind.Object)
                {
                    return;
                }
                foreach (var p in ti.Properties.ToList())
                {
                    var t = p.PropertyType;
                    var laDieuHuong = (t.Namespace?.StartsWith("MTAAccess.Web.Models", StringComparison.Ordinal) == true && t.IsClass)
                                      || (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(ICollection<>));
                    if (laDieuHuong || (boQuaNhayCam && NhayCam.Contains(p.Name)))
                    {
                        ti.Properties.Remove(p);
                    }
                }
            }
        }
    };
}
