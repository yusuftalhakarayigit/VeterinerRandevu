using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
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
        private readonly IHttpContextAccessor _httpContextAccessor;

        public VetMcpTools(
            ApplicationDbContext context,
            AppointmentService appointmentService,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _appointmentService = appointmentService;
            _httpContextAccessor = httpContextAccessor;
        }

        private (string? UserId, bool IsAdminOrVet) GetCurrentUser()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdminOrVet = user?.IsInRole("Admin") == true || user?.IsInRole("Veteriner") == true;
            return (userId, isAdminOrVet);
        }

        [McpServerTool, Description("Belirtilen hizmet ve tarih için uygun veteriner hekim ve saatleri listeler.")]
        public async Task<object> uygun_saatler(int hizmetId, string tarih)
        {
            if (!DateTime.TryParse(tarih, out var date))
                return new { error = "Geçersiz tarih formatı. Örnek: 2026-12-20" };

            return await _appointmentService.GetAvailableSlotsAsync(hizmetId, date);
        }

        [McpServerTool, Description("Giriş yapmış kullanıcının evcil hayvanına ait geçmiş ve yaklaşan aşı takvimini döner.")]
        public async Task<object> asi_takvimi(string hayvanAdi)
        {
            var (userId, isAdminOrVet) = GetCurrentUser();
            if (string.IsNullOrEmpty(userId))
                return new { error = "Bu aracı kullanmak için giriş yapmalısınız." };

            var query = _context.VaccineRecords
                .Include(v => v.Pet)
                .Where(v => v.Pet != null && v.Pet.Name.ToLower() == hayvanAdi.ToLower());

            // Admin veya Veteriner değilse sadece kendi hayvanının verisini görebilir
            if (!isAdminOrVet)
                query = query.Where(v => v.Pet!.OwnerId == userId);

            var vaccines = await query
                .OrderByDescending(v => v.DateAdministered)
                .Select(v => new
                {
                    Hayvan = v.Pet!.Name,
                    Asi = v.VaccineName,
                    YapildigiTarih = v.DateAdministered.ToString("yyyy-MM-dd"),
                    SonrakiDoz = v.NextDueDate.HasValue ? v.NextDueDate.Value.ToString("yyyy-MM-dd") : null
                })
                .ToListAsync();

            return vaccines.Any() ? vaccines : new { message = $"{hayvanAdi} için yetkiniz dahilinde aşı kaydı bulunamadı." };
        }

        [McpServerTool, Description("Giriş yapmış kullanıcı adına Bekliyor durumunda yeni bir randevu oluşturur; çakışma varsa nedenini açıklar.")]
        public async Task<object> randevu_olustur(int petId, int hizmetId, int vetId, string tarihSaat)
        {
            var (userId, isAdminOrVet) = GetCurrentUser();
            if (string.IsNullOrEmpty(userId))
                return new { success = false, message = "Randevu oluşturmak için giriş yapmalısınız." };

            if (!DateTime.TryParse(tarihSaat, out var dt))
                return new { success = false, message = "Geçersiz tarih/saat formatı. Örnek: 2026-12-20 14:00" };

            var pet = await _context.Pets.FindAsync(petId);
            if (pet == null)
                return new { success = false, message = "Evcil hayvan bulunamadı." };

            // Başkasının hayvanına randevu oluşturulmasını engelle
            if (!isAdminOrVet && pet.OwnerId != userId)
                return new { success = false, message = "Bu evcil hayvan için randevu oluşturma yetkiniz yok." };

            var result = await _appointmentService.CreateAppointmentAsync(pet.OwnerId, petId, hizmetId, vetId, dt);
            return new { result.Success, result.Message, AppointmentId = result.Appointment?.Id };
        }
    }
}