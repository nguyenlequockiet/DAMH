using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;
using OfficeOpenXml;
using System.ComponentModel;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<WebBanMyPham.Models.WebMyPhamSimpleContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WebMyPhamSimpleContext")
    ?? "Server=localhost;Database=WebMyPhamSimple;Trusted_Connection=True;TrustServerCertificate=True;"));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.IsEssential = true;
});
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=HomeAdmin}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=Index}/{id?}");

app.Run();