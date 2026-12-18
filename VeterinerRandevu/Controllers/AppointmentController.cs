using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;
using VeterinerRandevu.Models.Entities;
using VeterinerRandevu.Services;

namespace VeterinerRandevu.Controllers
{
    [Authorize]
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AppointmentService _appointmentService;
        private readonly UserManager<IdentityUser> _userManager;

        public AppointmentController(
            ApplicationDbContext context,
            AppointmentService appointmentService,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _appointmentService = appointmentService;
            _userManager = userManager;
        }

        // Üye sadece kendi randevularını görür
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var list = await _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Service)
                .Include(a => a.Vet)
                .Where(a => a.OwnerId == userId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            ViewBag.Pets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();
            ViewBag.Services = await _context.Services.ToListAsync();
            ViewBag.Vets = await _context.Vets.Include(v => v.Availabilities).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int petId, int serviceId, int vetId, DateTime appointmentDate)
        {
            var userId = _userManager.GetUserId(User)!;
            var result = await _appointmentService.CreateAppointmentAsync(userId, petId, serviceId, vetId, appointmentDate);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = result.Message;
            ViewBag.Pets = await _context.Pets.Where(p => p.OwnerId == userId).ToListAsync();
            ViewBag.Services = await _context.Services.ToListAsync();
            ViewBag.Vets = await _context.Vets.Include(v => v.Availabilities).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var app = await _context.Appointments.FindAsync(id);
            if (app == null) return NotFound();
            if (app.OwnerId != userId && !User.IsInRole("Admin")) return Forbid();

            app.Status = AppointmentStatus.IptalEdildi;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}