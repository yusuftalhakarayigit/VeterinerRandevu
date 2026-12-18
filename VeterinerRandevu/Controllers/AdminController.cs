using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Services = await _context.Services.ToListAsync();
            ViewBag.Vets = await _context.Vets
                .Include(v => v.Availabilities)
                .Include(v => v.VetServices)
                .Include(v => v.User)
                .ToListAsync();
            ViewBag.TotalAppointments = await _context.Appointments.CountAsync();
            ViewBag.TotalRevenue = await _context.Appointments
                .Where(a => a.Status == AppointmentStatus.Tamamlandi || a.Status == AppointmentStatus.Onaylandi)
                .SumAsync(a => a.Price);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddService(Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hizmet eklendi.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(int id)
        {
            var s = await _context.Services.FindAsync(id);
            if (s != null) { _context.Services.Remove(s); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }

        // E-posta ve şifre ile yeni veteriner oluşturur (Giriş yapabilir)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVet(string fullName, string specialty, string? phone, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Error"] = "Veteriner e-postası ve şifresi zorunludur.";
                return RedirectToAction(nameof(Index));
            }

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                TempData["Error"] = "Bu e-posta adresi zaten kayıtlı.";
                return RedirectToAction(nameof(Index));
            }

            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            await _userManager.AddToRoleAsync(user, "Veteriner");

            var vet = new Vet
            {
                FullName = fullName,
                Specialty = specialty,
                Phone = phone,
                UserId = user.Id
            };
            _context.Vets.Add(vet);
            await _context.SaveChangesAsync();

            // Varsayılan olarak tüm hizmetleri verebilsin
            var services = await _context.Services.ToListAsync();
            foreach (var s in services)
            {
                _context.VetServiceItems.Add(new VetServiceItem { VetId = vet.Id, ServiceId = s.Id });
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{fullName} sisteme eklendi. Giriş: {email}";
            return RedirectToAction(nameof(Index));
        }

        // Hekim müsaitlik saati ekleme veya güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetAvailability(int vetId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime)
        {
            if (endTime <= startTime)
            {
                TempData["Error"] = "Bitiş saati başlangıç saatinden sonra olmalıdır.";
                return RedirectToAction(nameof(Index));
            }

            var existing = await _context.VetAvailabilities
                .FirstOrDefaultAsync(a => a.VetId == vetId && a.DayOfWeek == dayOfWeek);

            if (existing != null)
            {
                existing.StartTime = startTime;
                existing.EndTime = endTime;
            }
            else
            {
                _context.VetAvailabilities.Add(new VetAvailability
                {
                    VetId = vetId,
                    DayOfWeek = dayOfWeek,
                    StartTime = startTime,
                    EndTime = endTime
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Hekim müsaitlik saati güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAvailability(int id)
        {
            var av = await _context.VetAvailabilities.FindAsync(id);
            if (av != null)
            {
                _context.VetAvailabilities.Remove(av);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        // Veteriner silme (bağlı randevu, hizmet, müsaitlik ve Identity hesabını güvenle temizler)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVet(int id)
        {
            var vet = await _context.Vets
                .Include(v => v.Appointments)
                .Include(v => v.Availabilities)
                .Include(v => v.VetServices)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vet == null) return NotFound();

            if (vet.Appointments.Any())
                _context.Appointments.RemoveRange(vet.Appointments);
            if (vet.Availabilities.Any())
                _context.VetAvailabilities.RemoveRange(vet.Availabilities);
            if (vet.VetServices.Any())
                _context.VetServiceItems.RemoveRange(vet.VetServices);

            var userId = vet.UserId;
            _context.Vets.Remove(vet);
            await _context.SaveChangesAsync();

            // Veterinerin giriş hesabını da temizle
            if (!string.IsNullOrEmpty(userId))
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                    await _userManager.DeleteAsync(user);
            }

            TempData["Success"] = $"{vet.FullName} sistemden silindi.";
            return RedirectToAction(nameof(Index));
        }

        // Veterinerin verebildiği hizmetleri checkbox ile güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVetServices(int vetId, List<int>? serviceIds)
        {
            var vet = await _context.Vets
                .Include(v => v.VetServices)
                .FirstOrDefaultAsync(v => v.Id == vetId);

            if (vet == null) return NotFound();

            // Mevcut ilişkileri temizle
            _context.VetServiceItems.RemoveRange(vet.VetServices);

            // Seçilen yeni hizmetleri ekle
            if (serviceIds != null && serviceIds.Any())
            {
                foreach (var serviceId in serviceIds.Distinct())
                {
                    _context.VetServiceItems.Add(new VetServiceItem
                    {
                        VetId = vetId,
                        ServiceId = serviceId
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"{vet.FullName} için hizmet yetkileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(int id, string name, int durationMinutes, decimal price)
        {
            var s = await _context.Services.FindAsync(id);
            if (s == null) return NotFound();
            s.Name = name;
            s.DurationMinutes = durationMinutes;
            s.Price = price;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hizmet güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVet(int id, string fullName, string specialty, string? phone)
        {
            var v = await _context.Vets.FindAsync(id);
            if (v == null) return NotFound();
            v.FullName = fullName;
            v.Specialty = specialty;
            v.Phone = phone;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hekim bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }
    }
}