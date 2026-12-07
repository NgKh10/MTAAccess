using Microsoft.Extensions.Caching.Memory;
using MTAAccess.Web.Models.NghiepVu;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Services.Implementations;

public sealed class PhamViService : IPhamViService
{
    private const string KhoaCache = "mta:cay_don_vi";
    private readonly ApplicationDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly INguoiDungHienTai _user;

    public PhamViService(ApplicationDbContext db, IMemoryCache cache, INguoiDungHienTai user)
    {
        _db = db;
        _cache = cache;
        _user = user;
    }

    public async Task<CayDonVi> CayAsync()
    {
        if (_cache.TryGetValue(KhoaCache, out CayDonVi? cay) && cay != null)
        {
            return cay;
        }
        cay = new CayDonVi(await _db.DonVis.AsNoTracking().ToListAsync());
        _cache.Set(KhoaCache, cay, TimeSpan.FromMinutes(10));
        return cay;
    }

    public async Task<IReadOnlyList<string>> LopCuaToiAsync()
    {
        if (string.IsNullOrEmpty(_user.MaDonVi))
        {
            return Array.Empty<string>();
        }
        var cay = await CayAsync();
        return cay.LopTrong(_user.MaDonVi);
    }

    public async Task<bool> TrongPhamViAsync(string? maDv)
    {
        if (string.IsNullOrEmpty(maDv) || string.IsNullOrEmpty(_user.MaDonVi))
        {
            return false;
        }
        var cay = await CayAsync();
        return cay.ThuocVe(maDv, _user.MaDonVi);
    }

    public async Task<IReadOnlyDictionary<int, string>> TenTaiKhoanAsync() =>
        await _db.NguoiDungs.AsNoTracking().Include(t => t.DonVi)
            .ToDictionaryAsync(t => t.Id, t => $"{t.DonVi!.TenDv} ({t.UserName})");

    public void XoaBoNhoDem() => _cache.Remove(KhoaCache);
}
