using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Controllers
{
    [Authorize(Roles = "Veteriner,Admin")]
    public class VetController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VetController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            IQueryable<Appointment> query = _context.Appointments
                .Include(a => a.Pet)
                .Include(a => a.Service)
                .Include(a => a.Vet)
                .Include(a => a.Owner);

            // Veteriner sadece kendi randevularını görür; Admin hepsini görür
            if (!User.IsInRole("Admin"))
            {
                var vet = await _context.Vets.FirstOrDefaultAsync(v => v.UserId == userId);
                if (vet == null) return View(new List<Appointment>());
                query = query.Where(a => a.VetId == vet.Id);
            }

            var list = await query.OrderByDescending(a => a.AppointmentDate).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus status, string? examinationNote)
        {
            var app = await _context.Appointments.Include(a => a.Vet).FirstOrDefaultAsync(a => a.Id == id);
            if (app == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (!User.IsInRole("Admin") && app.Vet?.UserId != userId)
                return Forbid();

            app.Status = status;
            if (!string.IsNullOrWhiteSpace(examinationNote))
                app.ExaminationNote = examinationNote;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Randevu güncellendi.";
            return RedirectToAction(nameof(Index));
        }
    }
}