using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Authorization;

/// <summary>
/// Bảo vệ Controller/Action theo ma trận phân quyền nhom_quyen × mô đun (bảng phan_quyen).
/// Ví dụ: [QuyenMoDun(MaMoDun.M05, MucQuyen.CapNhat)] cho thao tác duyệt.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class QuyenMoDunAttribute : AuthorizeAttribute
{
    public const string TienTo = "MODUN:";

    public QuyenMoDunAttribute(string maMoDun, MucQuyen muc = MucQuyen.Xem)
    {
        MaMoDun = maMoDun;
        Muc = muc;
        Policy = $"{TienTo}{maMoDun}:{(int)muc}";
    }

    public string MaMoDun { get; }
    public MucQuyen Muc { get; }
}

public sealed class QuyenMoDunRequirement : IAuthorizationRequirement
{
    public QuyenMoDunRequirement(string maMoDun, MucQuyen muc)
    {
        MaMoDun = maMoDun;
        Muc = muc;
    }

    public string MaMoDun { get; }
    public MucQuyen Muc { get; }
}

/// <summary>Kiểm tra quyền phía máy chủ, không phụ thuộc việc menu có hiển thị hay không.</summary>
public sealed class QuyenMoDunHandler : AuthorizationHandler<QuyenMoDunRequirement>
{
    private readonly IPhanQuyenService _phanQuyen;

    public QuyenMoDunHandler(IPhanQuyenService phanQuyen)
    {
        _phanQuyen = phanQuyen;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, QuyenMoDunRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }
        if (!byte.TryParse(context.User.FindFirstValue(MtaClaims.NhomQuyen), out var nhom))
        {
            return;
        }
        var muc = await _phanQuyen.MucQuyenAsync(nhom, requirement.MaMoDun);
        if (muc >= requirement.Muc)
        {
            context.Succeed(requirement);
        }
    }
}

/// <summary>Tạo chính sách động cho tên dạng "MODUN:M04:2" thay vì khai báo trước 30 chính sách.</summary>
public sealed class QuyenMoDunPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public QuyenMoDunPolicyProvider(IOptions<AuthorizationOptions> options) : base(options)
    {
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(QuyenMoDunAttribute.TienTo, StringComparison.Ordinal))
        {
            var parts = policyName[QuyenMoDunAttribute.TienTo.Length..].Split(':');
            if (parts.Length == 2 && int.TryParse(parts[1], out var muc))
            {
                return new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddRequirements(new QuyenMoDunRequirement(parts[0], (MucQuyen)muc))
                    .Build();
            }
        }
        return await base.GetPolicyAsync(policyName);
    }
}
