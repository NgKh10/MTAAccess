using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace MTAAccess.Web.Helpers;

public enum LoaiThongBao
{
    ThanhCong,
    Loi,
    CanhBao
}

/// <summary>Thông báo một lần (qua TempData) hiển thị bởi partial _Notification sau khi chuyển trang.</summary>
public static class ThongBao
{
    public const string Khoa = "mta.thong_bao";
    public const string KhoaLoai = "mta.thong_bao_loai";

    public static void Dat(ITempDataDictionary tempData, LoaiThongBao loai, string noiDung)
    {
        tempData[Khoa] = noiDung;
        tempData[KhoaLoai] = loai.ToString();
    }

    public static (LoaiThongBao Loai, string NoiDung)? Lay(ITempDataDictionary tempData)
    {
        if (tempData[Khoa] is not string s || string.IsNullOrEmpty(s))
        {
            return null;
        }
        var loai = Enum.TryParse<LoaiThongBao>(tempData[KhoaLoai] as string, out var l) ? l : LoaiThongBao.ThanhCong;
        return (loai, s);
    }
}
