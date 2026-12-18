using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClinicApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ClinicApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /api/ClinicApi/vets
        [HttpGet("vets")]
        public async Task<IActionResult> GetVets()
        {
            var vets = await _context.Vets
                .Select(v => new { v.Id, v.FullName, v.Specialty, v.Phone })
                .ToListAsync();
            return Ok(vets);
        }

        // GET: /api/ClinicApi/services/report
        [HttpGet("services/report")]
        public async Task<IActionResult> GetServiceReport()
        {
            var report = await _context.Services
                .Select(s => new
                {
                    ServiceName = s.Name,
                    AppointmentCount = s.Appointments.Count(),
                    TotalRevenue = s.Appointments
                        .Where(a => a.Status == AppointmentStatus.Onaylandi || a.Status == AppointmentStatus.Tamamlandi)
                        .Sum(a => a.Price)
                })
                .ToListAsync();
            return Ok(report);
        }

        // GET: /api/ClinicApi/pets/1/vaccines
        [HttpGet("pets/{petId}/vaccines")]
        public async Task<IActionResult> GetPetVaccines(int petId)
        {
            var exists = await _context.Pets.AnyAsync(p => p.Id == petId);
            if (!exists) return NotFound(new { message = "Evcil hayvan bulunamadı." });

            var vaccines = await _context.VaccineRecords
                .Where(v => v.PetId == petId)
                .OrderByDescending(v => v.DateAdministered)
                .Select(v => new { v.VaccineName, v.DateAdministered, v.NextDueDate, v.Notes })
                .ToListAsync();
            return Ok(vaccines);
        }
    }
}