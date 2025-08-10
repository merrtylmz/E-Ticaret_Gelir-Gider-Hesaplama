using GelirTablosuProjesi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    // Cookie'lere 'Secure' bayraðýný ekler, yani sadece HTTPS üzerinden gönderilirler.
    options.Secure = CookieSecurePolicy.Always;
    // SameSite özelliðini Lax olarak ayarlar, bu güvenlik için iyi bir varsayýlandýr.
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCookiePolicy();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Gelir}/{action=AylikKazanc}/{id?}");

app.Run();
