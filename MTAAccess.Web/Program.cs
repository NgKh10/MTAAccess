using Microsoft.AspNetCore.HttpOverrides;
using MTAAccess.Web.Data;
using MTAAccess.Web.Data.Seed;
using MTAAccess.Web.Extensions;
using MTAAccess.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

using var loggerFactory = LoggerFactory.Create(l => l.AddConsole());
var startupLog = loggerFactory.CreateLogger("MTAAccess.KhoiDong");

builder.Services
    .AddMtaDuLieu(builder.Configuration, builder.Environment, startupLog)
    .AddMtaXacThuc()
    .AddMtaNghiepVu(builder.Configuration);

var cauHinh = builder.Configuration.GetSection(CauHinhHeThong.Muc).Get<CauHinhHeThong>() ?? new CauHinhHeThong();
if (cauHinh.BatBuocHttps)
{
    builder.Services.AddHsts(o => o.MaxAge = TimeSpan.FromDays(180));
}

var app = builder.Build();

// Công cụ phụ: xuất dữ liệu giả lập ra script SQL (Database/SeedData) rồi thoát.
var viTri = Array.IndexOf(args, "--xuat-sql-du-lieu-mau");
if (viTri >= 0)
{
    var duongDan = viTri + 1 < args.Length ? args[viTri + 1] : "seed.sql";
    await XuatSqlDuLieuMau.XuatAsync(duongDan, cauHinh.MatKhauMau, app.Services.GetRequiredService<QuyDinh>());
    Console.WriteLine($"Đã ghi {duongDan}");
    return;
}

await KhoiTaoCsdl.ChayAsync(app.Services, app.Logger);

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Loi/500");
}
if (cauHinh.BatBuocHttps)
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedProto });
app.UseMiddleware<TieuDeBaoMatMiddleware>();
app.UseStatusCodePagesWithReExecute("/Loi/{0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();

/// <summary>Khai báo để dự án kiểm thử dùng WebApplicationFactory.</summary>
public partial class Program;
