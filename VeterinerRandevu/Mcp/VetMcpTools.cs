using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using VeterinerRandevu.Data;
using VeterinerRandevu.Services;

namespace VeterinerRandevu.Mcp
{
    [McpServerToolType]
    public class VetMcpTools
    {
        private readonly ApplicationDbContext _context;
        private readonly AppointmentService _appointmentService;

        public VetMcpTools(ApplicationDbContext context, AppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        [McpServerTool, Description("Belirtilen hizmet ve tarih için uygun veteriner hekim ve saatleri listeler.")]
        public async Task<object> uygun_saatler(int hizmetId, string tarih)
        {
            if (!DateTime.TryParse(tarih, out var date))
                return new { error = "Geçersiz tarih formatı. Örnek: 2026-12-20" };

            return await _appointmentService.GetAvailableSlotsAsync(hizmetId, date);
        }

        [McpServerTool, Description("Belirtilen evcil hayvanın geçmiş ve yaklaşan aşı takvimini döner.")]
        public async Task<object> asi_takvimi(string hayvanAdi)
        {
            var vaccines = await _context.VaccineRecords
                .Include(v => v.Pet)
                .Where(v => v.Pet != null && v.Pet.Name.ToLower() == hayvanAdi.ToLower())
                .OrderByDescending(v => v.DateAdministered)
                .Select(v => new
                {
                    Hayvan = v.Pet!.Name,
                    Asi = v.VaccineName,
                    YapildigiTarih = v.DateAdministered.ToString("yyyy-MM-dd"),
                    SonrakiDoz = v.NextDueDate.HasValue ? v.NextDueDate.Value.ToString("yyyy-MM-dd") : null
                })
                .ToListAsync();

            return vaccines.Any() ? vaccines : new { message = $"{hayvanAdi} için aşı kaydı bulunamadı." };
        }

        [McpServerTool, Description("Bekliyor durumunda yeni bir randevu oluşturur; çakışma varsa nedenini açıklar.")]
        public async Task<object> randevu_olustur(string ownerId, int petId, int hizmetId, int vetId, string tarihSaat)
        {
            if (!DateTime.TryParse(tarihSaat, out var dt))
                return new { success = false, message = "Geçersiz tarih/saat formatı." };

            var result = await _appointmentService.CreateAppointmentAsync(ownerId, petId, hizmetId, vetId, dt);
            return new { result.Success, result.Message, AppointmentId = result.Appointment?.Id };
        }
    }
}