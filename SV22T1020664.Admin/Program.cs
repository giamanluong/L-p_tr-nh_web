using Microsoft.AspNetCore.Authentication.Cookies;
using SV22T1020664.Admin;
using SV22T1020664.BusinessLayers;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình các dịch vụ MVC và Truy cập HttpContext
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 2. Cấu hình xác thực bằng Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = "SV22T1020664.Admin.Auth";
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(1);
                });

// 3. Khởi tạo chuỗi kết nối cho Business Layer
string connectionString = builder.Configuration.GetConnectionString("LiteCommerceDB") ?? "";
Configuration.Initialize(connectionString);



var app = builder.Build();

// 5. Khởi tạo ApplicationContext
ApplicationContext.Configure
(
    app.Services.GetRequiredService<IHttpContextAccessor>(),
    app.Services.GetRequiredService<IWebHostEnvironment>(),
    app.Configuration
);

// 6. Cấu hình HTTP Request Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// BỎ app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// 7. Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();