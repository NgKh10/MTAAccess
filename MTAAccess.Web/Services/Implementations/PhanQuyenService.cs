using Microsoft.Extensions.Caching.Memory;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Services.Implementations;

public sealed class PhanQuyenService : IPhanQuyenService
{
    private const string KhoaCache = "mta:phan_quyen";
    private readonly ApplicationDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly INguoiDungHienTai _user;

    public PhanQuyenService(ApplicationDbContext db, IMemoryCache cache, INguoiDungHienTai user)
    {
        _db = db;
        _cache = cache;
        _user = user;
    }

    private async Task<Dictionary<(byte, string), string>> BangAsync()
    {
        if (_cache.TryGetValue(KhoaCache, out Dictionary<(byte, string), string>? bang) && bang != null)
        {
            return bang;
        }
        var rows = await _db.PhanQuyens.AsNoTracking().ToListAsync();
        bang = GopTheoMoDun(rows).ToDictionary(x => x.Key, x => x.Value);
        _cache.Set(KhoaCache, bang, TimeSpan.FromMinutes(10));
        return bang;
    }

    /// <summary>
    /// Gộp các dòng PHANQUYEN theo mô đun: có quyền "MxxC" là "C" (cập nhật, xử lý), chỉ có "Mxx" là "X" (xem).
    /// Quyền cập nhật luôn kèm quyền xem.
    /// </summary>
    public static Dictionary<(byte MaNhom, string MaMoDun), string> GopTheoMoDun(IEnumerable<PhanQuyen> rows)
    {
        var kq = new Dictionary<(byte, string), string>();
        foreach (var p in rows)
        {
            var capNhat = p.MaQuyen.Length > 3 && p.MaQuyen.EndsWith(Quyen.HauToCapNhat, StringComparison.Ordinal);
            var maMoDun = capNhat ? p.MaQuyen[..^Quyen.HauToCapNhat.Length] : p.MaQuyen;
            if (capNhat || !kq.ContainsKey((p.MaNhom, maMoDun)))
            {
                kq[(p.MaNhom, maMoDun)] = capNhat ? "C" : "X";
            }
        }
        return kq;
    }

    public async Task<MucQuyen> MucQuyenAsync(byte maNhom, string maMoDun)
    {
        if (maMoDun == MaMoDun.TrangLamViec)
        {
            return MucQuyen.Xem;
        }
        var bang = await BangAsync();
        return bang.TryGetValue((maNhom, maMoDun), out var q) ? (q == "C" ? MucQuyen.CapNhat : MucQuyen.Xem) : MucQuyen.Khong;
    }

    public Task<MucQuyen> MucQuyenCuaToiAsync(string maMoDun) => MucQuyenAsync((byte)_user.NhomQuyen, maMoDun);

    public async Task<bool> DuocXemAsync(string maMoDun) => await MucQuyenCuaToiAsync(maMoDun) >= MucQuyen.Xem;

    public async Task<bool> DuocCapNhatAsync(string maMoDun) => await MucQuyenCuaToiAsync(maMoDun) == MucQuyen.CapNhat;

    public void XoaBoNhoDem() => _cache.Remove(KhoaCache);
}
