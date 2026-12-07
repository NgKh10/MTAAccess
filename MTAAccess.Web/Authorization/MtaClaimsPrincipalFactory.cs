using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace MTAAccess.Web.Authorization;

/// <summary>
/// Đưa nhóm quyền và đơn vị của tài khoản vào cookie đăng nhập. Đơn vị (NGUOIDUNG.donvi) là gốc của phạm vi dữ liệu:
/// tài khoản lớp thấy lớp mình, đại đội thấy các lớp của đại đội, tiểu đoàn thấy các đại đội, Học viện thấy toàn bộ.
/// </summary>
public sealed class MtaClaimsPrincipalFactory : UserClaimsPrincipalFactory<NguoiDung>
{
    private readonly ApplicationDbContext _db;
    private readonly TimeProvider _clock;

    public MtaClaimsPrincipalFactory(UserManager<NguoiDung> userManager, IOptions<IdentityOptions> options, ApplicationDbContext db, TimeProvider clock)
        : base(userManager, options)
    {
        _db = db;
        _clock = clock;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(NguoiDung user)
    {
        var id = await base.GenerateClaimsAsync(user);
        var nhom = await _db.NhomQuyens.AsNoTracking().FirstOrDefaultAsync(n => n.MaNhom == user.NhomQuyen);
        var tenDv = await _db.DonVis.AsNoTracking().Where(d => d.MaDv == user.MaDv).Select(d => d.TenDv).FirstOrDefaultAsync() ?? string.Empty;

        id.AddClaim(new Claim(MtaClaims.NhomQuyen, user.NhomQuyen.ToString(CultureInfo.InvariantCulture)));
        id.AddClaim(new Claim(MtaClaims.TenNhom, nhom?.TenNhom ?? string.Empty));
        id.AddClaim(new Claim(MtaClaims.MaDonVi, user.MaDv));
        id.AddClaim(new Claim(MtaClaims.TenDonVi, tenDv));
        id.AddClaim(new Claim(MtaClaims.DangNhapLuc, _clock.GetLocalNow().DateTime.ToString("o", CultureInfo.InvariantCulture)));
        return id;
    }
}
