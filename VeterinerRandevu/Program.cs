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
    // Sunucu her yeniden başladığında çerez adı değişir; eski oturum otomatik düşer
    options.Cookie.Name = $"PatiparkAuth_{Guid.NewGuid():N}";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = false;
    options.Cookie.MaxAge = null;
});

builder.Services.AddScoped<VeterinerRandevu.Services.AppointmentService>();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<VeterinerRandevu.Mcp.VetMcpTools>();

var app = builder.Build();

// Başlangıç verilerini (Roller, Admin, Klinik, Hizmetler, Örnek Hekim vb.) yükle
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/mcp"),
    appBuilder => appBuilder.UseHttpsRedirection()
);
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();

app.Use(async (context, next) =>
{
    var headerKey = context.Request.Headers["X-API-Key"].FirstOrDefault();
    var queryKey = context.Request.Query["apiKey"].FirstOrDefault();

    if (context.Request.Path.StartsWithSegments("/mcp") &&
        context.User.Identity?.IsAuthenticated != true &&
        (headerKey == "patipark-mcp-2026" || queryKey == "patipark-mcp-2026"))
    {
        var claims = new[]
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "mcp-admin"),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, "MCP Admin"),
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Admin")
        };
        var identity = new System.Security.Claims.ClaimsIdentity(claims, "ApiKey");
        context.User = new System.Security.Claims.ClaimsPrincipal(identity);
    }
    await next();
});

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapMcp("/mcp").RequireAuthorization();
app.Run();