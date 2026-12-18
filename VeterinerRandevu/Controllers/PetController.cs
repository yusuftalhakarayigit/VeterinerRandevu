using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Controllers
{
    [Authorize]
    public class PetController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public PetController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // Üyenin yalnızca kendi evcil hayvanlarını listeler
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var pets = await _context.Pets
                .Include(p => p.Vaccines)
                .Where(p => p.OwnerId == userId)
                .ToListAsync();
            return View(pets);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pet pet, IFormFile? photo)
        {
            var userId = _userManager.GetUserId(User)!;
            pet.OwnerId = userId;
            ModelState.Remove("OwnerId");

            if (!ModelState.IsValid) return View(pet);

            if (photo != null && photo.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }
                pet.PhotoUrl = "/uploads/" + fileName;
            }

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // IDOR Korumalı Detay ve Aşı Geçmişi Sayfası
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            var pet = await _context.Pets
                .Include(p => p.Vaccines.OrderByDescending(v => v.DateAdministered))
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Vet)
                .Include(p => p.Appointments)
                    .ThenInclude(a => a.Service)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pet == null) return NotFound();
            if (pet.OwnerId != userId && !User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
                return Forbid();

            return View(pet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVaccine(VaccineRecord vaccine)
        {
            var userId = _userManager.GetUserId(User);
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == vaccine.PetId);
            if (pet == null) return NotFound();
            if (pet.OwnerId != userId && !User.IsInRole("Admin") && !User.IsInRole("Veteriner"))
                return Forbid();

            if (ModelState.IsValid)
            {
                _context.VaccineRecords.Add(vaccine);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = vaccine.PetId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var pet = await _context.Pets
                .Include(p => p.Appointments)
                .Include(p => p.Vaccines)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pet == null) return NotFound();
            if (pet.OwnerId != userId && !User.IsInRole("Admin")) return Forbid();

            // Önce bağlı randevu ve aşı kayıtlarını temizle (FOREIGN KEY hatasını önler)
            if (pet.Appointments.Any())
                _context.Appointments.RemoveRange(pet.Appointments);
            if (pet.Vaccines.Any())
                _context.VaccineRecords.RemoveRange(pet.Vaccines);

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}