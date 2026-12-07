using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using MTAAccess.Web.Authorization;
using MTAAccess.Web.Filters;
using MTAAccess.Web.Services.Implementations;
using MTAAccess.Web.Services.Interfaces;

namespace MTAAccess.Web.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Đăng ký ApplicationDbContext theo chế độ dữ liệu. Chế độ SqlServer mà không có chuỗi kết nối
    /// hoặc không kết nối được thì tự chuyển sang Demo (SQLite) để ứng dụng vẫn khởi động được.
    /// </summary>
    public static IServiceCollection AddMtaDuLieu(this IServiceCollection services, IConfiguration config, IHostEnvironment env, ILogger? log = null)
    {
        var cauHinh = config.GetSection(CauHinhHeThong.Muc).Get<CauHinhHeThong>() ?? new CauHinhHeThong();
        var cheDo = cauHinh.CheDoDuLieu;
        string? ghiChu = null;
        var chuoiSql = config.GetConnectionString("SqlServer");

        if (string.Equals(cheDo, CauHinhHeThong.CheDo.SqlServer, StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(chuoiSql))
            {
                ghiChu = "Chưa cấu hình chuỗi kết nối SQL Server, đang chạy chế độ Demo.";
                cheDo = CauHinhHeThong.CheDo.Demo;
            }
            else if (!KetNoiDuoc(chuoiSql, out var loi))
            {
                ghiChu = "Không kết nối được SQL Server, đang chạy chế độ Demo.";
                log?.LogWarning("Không kết nối được SQL Server ({Loi}). Chuyển sang chế độ Demo.", loi);
                cheDo = CauHinhHeThong.CheDo.Demo;
            }
            else
            {
                cheDo = CauHinhHeThong.CheDo.SqlServer;
            }
        }
        else
        {
            cheDo = CauHinhHeThong.CheDo.Demo;
        }

        services.AddSingleton(new TrangThaiDuLieu(cheDo, ghiChu));
        // Lưu khóa bảo vệ dữ liệu (cookie đăng nhập, mã chống giả mạo) trong App_Data để phiên không mất khi khởi động lại.
        services.AddDataProtection()
            .SetApplicationName("MTAAccess")
            .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(env.ContentRootPath, "App_Data", "Keys")));
        if (cheDo == CauHinhHeThong.CheDo.SqlServer)
        {
            services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(chuoiSql));
        }
        else
        {
            var chuoi = config.GetConnectionString("Demo");
            if (string.IsNullOrWhiteSpace(chuoi))
            {
                chuoi = "Data Source=App_Data/mta_access_demo.db";
            }
            var sb = new SqliteConnectionStringBuilder(chuoi);
            if (!Path.IsPathRooted(sb.DataSource) && sb.DataSource != ":memory:")
            {
                sb.DataSource = Path.Combine(env.ContentRootPath, sb.DataSource);
                Directory.CreateDirectory(Path.GetDirectoryName(sb.DataSource)!);
            }
            var chuoiDayDu = sb.ToString();
            services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(chuoiDayDu));
        }
        return services;
    }

    private static bool KetNoiDuoc(string chuoi, out string? loi)
    {
        loi = null;
        try
        {
            var sb = new SqlConnectionStringBuilder(chuoi) { ConnectTimeout = 5, InitialCatalog = "master" };
            using var cn = new SqlConnection(sb.ConnectionString);
            cn.Open();
            return true;
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or ArgumentException or PlatformNotSupportedException)
        {
            loi = ex.GetType().Name;
            return false;
        }
    }

    /// <summary>ASP.NET Core Identity trên bảng tai_khoan + cookie xác thực + phân quyền theo mô đun.</summary>
    public static IServiceCollection AddMtaXacThuc(this IServiceCollection services)
    {
        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
        services.AddIdentityCore<NguoiDung>(o =>
            {
                o.Password.RequiredLength = 6;
                o.Password.RequireDigit = true;
                o.Password.RequireUppercase = false;
                o.Password.RequireLowercase = false;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.AllowedForNewUsers = true;
                o.Lockout.MaxFailedAccessAttempts = TaiKhoanService.SoLanSaiToiDa;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                o.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyz0123456789._";
                o.SignIn.RequireConfirmedAccount = false;
            })
            .AddSignInManager()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddClaimsPrincipalFactory<MtaClaimsPrincipalFactory>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(o =>
        {
            o.Cookie.Name = "MTAAccess.Auth";
            o.Cookie.HttpOnly = true;
            o.Cookie.SameSite = SameSiteMode.Strict;
            o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            o.LoginPath = "/Account/Login";
            o.LogoutPath = "/Account/Logout";
            o.AccessDeniedPath = "/Account/AccessDenied";
            o.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            o.SlidingExpiration = true;
        });
        // Tài khoản bị khóa, đổi mật khẩu hoặc đổi nhóm quyền: phiên đang mở bị kiểm tra lại sau tối đa 1 phút.
        services.Configure<SecurityStampValidatorOptions>(o =>
        {
            o.ValidationInterval = TimeSpan.FromMinutes(1);
            // Giữ mã dòng LSDANGNHAP và giờ đăng nhập khi phiên được làm mới.
            o.OnRefreshingPrincipal = ctx =>
            {
                var cu = ctx.CurrentPrincipal;
                var moi = ctx.NewPrincipal?.Identities.FirstOrDefault();
                if (cu != null && moi != null)
                {
                    foreach (var loai in new[] { MtaClaims.MaLsdn, MtaClaims.DangNhapLuc })
                    {
                        var c = cu.FindFirst(loai);
                        if (c != null)
                        {
                            foreach (var x in moi.FindAll(loai).ToList())
                            {
                                moi.RemoveClaim(x);
                            }
                            moi.AddClaim(new System.Security.Claims.Claim(loai, c.Value));
                        }
                    }
                }
                return Task.CompletedTask;
            };
        });

        services.AddSingleton<IAuthorizationPolicyProvider, QuyenMoDunPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, QuyenMoDunHandler>();
        services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        services.AddAntiforgery(o =>
        {
            o.Cookie.Name = "MTAAccess.Csrf";
            o.Cookie.SameSite = SameSiteMode.Strict;
            o.Cookie.HttpOnly = true;
            o.HeaderName = "X-CSRF-TOKEN";
        });
        return services;
    }

    /// <summary>Các dịch vụ nghiệp vụ (Service Layer) và MVC.</summary>
    public static IServiceCollection AddMtaNghiepVu(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<CauHinhHeThong>(config.GetSection(CauHinhHeThong.Muc));
        // Quy định nghiệp vụ không có bảng trong ERD (tỷ lệ vé, năm nhập học, khung giờ, ngưỡng): đọc từ cấu hình.
        var quyDinh = config.GetSection(QuyDinh.Muc).Get<QuyDinh>();
        if (quyDinh == null || quyDinh.TyLeVe.Count == 0)
        {
            var macDinh = QuyDinh.MacDinh();
            if (quyDinh != null)
            {
                macDinh.NamNhapHoc = quyDinh.NamNhapHoc;
            }
            quyDinh = macDinh;
        }
        services.AddSingleton(quyDinh);
        services.AddSingleton(TimeProvider.System);
        services.AddMemoryCache();
        services.AddHttpContextAccessor();
        // Không mã hóa chữ tiếng Việt thành thực thể HTML (vẫn mã hóa các ký tự đặc biệt để chống XSS).
        services.AddWebEncoders(o => o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(System.Text.Unicode.UnicodeRanges.All));

        services.AddScoped<INguoiDungHienTai, NguoiDungHienTai>();
        services.AddScoped<IPhanQuyenService, PhanQuyenService>();
        services.AddScoped<IPhamViService, PhamViService>();
        services.AddScoped<INhatKyService, NhatKyService>();
        services.AddScoped<IDangKyTruyVanService, DangKyTruyVanService>();
        services.AddScoped<IQuyTacService, QuyTacService>();
        services.AddScoped<IDangKyService, DangKyService>();
        services.AddScoped<IXetDuyetService, XetDuyetService>();
        services.AddScoped<ITongHopService, TongHopService>();
        services.AddScoped<IGiayToService, GiayToService>();
        services.AddScoped<IRaVaoService, RaVaoService>();
        services.AddScoped<ILichSuService, LichSuService>();
        services.AddScoped<IViPhamService, ViPhamService>();
        services.AddScoped<IBaoCaoService, BaoCaoService>();
        services.AddScoped<IDieuHanhService, DieuHanhService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IDanhMucService, DanhMucService>();
        services.AddScoped<INhanSuService, NhanSuService>();
        services.AddHttpClient(TinhThanhService.TenHttpClient, c => c.Timeout = TimeSpan.FromSeconds(3));
        services.AddSingleton<ITinhThanhService, TinhThanhService>();
        services.AddScoped<ITaiKhoanService, TaiKhoanService>();
        services.AddScoped<ISaoLuuService, SaoLuuService>();

        services.AddControllersWithViews(o =>
        {
            o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            o.Filters.Add<GhiLoiNghiepVuFilter>();
        });
        services.AddRouting(o => o.LowercaseUrls = false);
        return services;
    }
}
