using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;

var builder = WebApplication.CreateBuilder(args);

// SQLite Veritabanı
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=vetcare.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// ASP.NET Core Identity (Ödevdeki "sau" şifresi için esnek kurallar)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddScoped<VeterinerRandevu.Services.AppointmentService>();
builder.Services.AddControllersWithViews();
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<VeterinerRandevu.Mcp.VetMcpTools>();

var app = builder.Build();

// Başlangıç verilerini (Roller, Admin, Klinik, Hizmetler, Örnek Hekim) yükle
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapMcp("/mcp");
app.Run();