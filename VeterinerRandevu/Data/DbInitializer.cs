using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Veritabanı yoksa otomatik oluştur ve bekleyen migration'ları uygula
            await context.Database.MigrateAsync();

            // 1. Roller
            string[] roles = { "Admin", "Veteriner", "Uye" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "b251210383@sakarya.edu.tr";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "sau");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Tek Klinik Bilgisi
            if (!await context.Clinics.AnyAsync())
            {
                context.Clinics.Add(new Clinic
                {
                    Name = "Patipark Veteriner Kliniği",
                    Address = "Serdivan, Sakarya",
                    Phone = "0264 000 00 00",
                    OpeningTime = new TimeSpan(9, 0, 0),
                    ClosingTime = new TimeSpan(18, 0, 0)
                });
                await context.SaveChangesAsync();
            }

            // 4. Örnek Hizmetler
            if (!await context.Services.AnyAsync())
            {
                context.Services.AddRange(
                    new Service { Name = "Genel Muayene", Description = "Rutin sağlık kontrolü", DurationMinutes = 30, Price = 500 },
                    new Service { Name = "Aşı Uygulaması", Description = "Karma, kuduz veya iç-dış parazit aşısı", DurationMinutes = 20, Price = 400 },
                    new Service { Name = "Diş Temizliği", Description = "Tartar temizliği ve ağız bakımı", DurationMinutes = 60, Price = 1500 },
                    new Service { Name = "Tıraş ve Bakım", Description = "Tüy kesimi, banyo ve tırnak bakımı", DurationMinutes = 45, Price = 600 }
                );
                await context.SaveChangesAsync();
            }

            // 5. Örnek Veteriner Hekim
            if (!await context.Vets.AnyAsync())
            {
                var vetEmail = "dr.ayse@patipark.com";
                var vetUser = await userManager.FindByEmailAsync(vetEmail);
                if (vetUser == null)
                {
                    vetUser = new IdentityUser
                    {
                        UserName = vetEmail,
                        Email = vetEmail,
                        EmailConfirmed = true
                    };
                    var res = await userManager.CreateAsync(vetUser, "vet123");
                    if (res.Succeeded)
                    {
                        await userManager.AddToRoleAsync(vetUser, "Veteriner");
                    }
                }

                var vet = new Vet
                {
                    FullName = "Dr. Ayşe Yılmaz",
                    Specialty = "Küçük Hayvan ve Cerrahi",
                    Phone = "0555 000 00 01",
                    UserId = vetUser.Id
                };
                context.Vets.Add(vet);
                await context.SaveChangesAsync();

                var services = await context.Services.ToListAsync();
                foreach (var s in services)
                {
                    context.VetServiceItems.Add(new VetServiceItem { VetId = vet.Id, ServiceId = s.Id });
                }

                // Pazartesi - Cuma 09:00 - 17:00 müsait
                foreach (DayOfWeek day in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday })
                {
                    context.VetAvailabilities.Add(new VetAvailability
                    {
                        VetId = vet.Id,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(17, 0, 0)
                    });
                }
                await context.SaveChangesAsync();
            }
        }
    }
}