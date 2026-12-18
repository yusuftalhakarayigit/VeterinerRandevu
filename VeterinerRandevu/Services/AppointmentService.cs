using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Data;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Services
{
    public class AppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Bir hekimin belirli bir gün ve saatte, verilen hizmet süresi için müsait olup olmadığını kontrol eder
        public async Task<(bool IsAvailable, string Reason)> CheckAvailabilityAsync(
            int vetId, int serviceId, DateTime startTime)
        {
            if (startTime < DateTime.Now)
                return (false, "Geçmiş bir tarih veya saate randevu alınamaz.");
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null) return (false, "Seçilen hizmet bulunamadı.");

            var vet = await _context.Vets
                .Include(v => v.VetServices)
                .Include(v => v.Availabilities)
                .FirstOrDefaultAsync(v => v.Id == vetId);
            if (vet == null) return (false, "Seçilen veteriner hekim bulunamadı.");

            if (!vet.VetServices.Any(vs => vs.ServiceId == serviceId))
                return (false, $"{vet.FullName} bu hizmeti vermemektedir.");

            var endTime = startTime.AddMinutes(service.DurationMinutes);
            var availability = vet.Availabilities.FirstOrDefault(a => a.DayOfWeek == startTime.DayOfWeek);

            if (availability == null)
                return (false, $"{vet.FullName} seçilen günde çalışmamaktadır.");

            if (startTime.TimeOfDay < availability.StartTime || endTime.TimeOfDay > availability.EndTime)
                return (false, $"Hekim bu saatte müsait değil. Çalışma aralığı: {availability.StartTime:hh\\:mm} - {availability.EndTime:hh\\:mm}");

            // Çakışma kontrolü (Reddedilen ve İptal edilenler hariç)
            var existingAppointments = await _context.Appointments
                .Where(a => a.VetId == vetId
                         && a.AppointmentDate.Date == startTime.Date
                         && a.Status != AppointmentStatus.Reddedildi
                         && a.Status != AppointmentStatus.IptalEdildi)
                .ToListAsync();

            foreach (var app in existingAppointments)
            {
                var appEnd = app.AppointmentDate.AddMinutes(app.DurationMinutes);
                if (startTime < appEnd && endTime > app.AppointmentDate)
                {
                    return (false, $"Seçilen saat {app.AppointmentDate:HH:mm} - {appEnd:HH:mm} arasındaki başka bir randevu ile çakışıyor.");
                }
            }

            return (true, "Müsait");
        }

        // Yeni randevu oluşturur ("Bekliyor" durumunda)
        public async Task<(bool Success, string Message, Appointment? Appointment)> CreateAppointmentAsync(
            string ownerId, int petId, int serviceId, int vetId, DateTime startTime)
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(p => p.Id == petId && p.OwnerId == ownerId);
            if (pet == null)
                return (false, "Evcil hayvan bulunamadı veya size ait değil.", null);

            var check = await CheckAvailabilityAsync(vetId, serviceId, startTime);
            if (!check.IsAvailable)
                return (false, check.Reason, null);

            var service = await _context.Services.FindAsync(serviceId);
            var appointment = new Appointment
            {
                PetId = petId,
                ServiceId = serviceId,
                VetId = vetId,
                OwnerId = ownerId,
                AppointmentDate = startTime,
                DurationMinutes = service!.DurationMinutes,
                Price = service.Price,
                Status = AppointmentStatus.Bekliyor
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return (true, "Randevunuz 'Bekliyor' durumunda oluşturuldu.", appointment);
        }

        // Belirli bir hizmet ve gün için boş saat aralıklarını döner (MCP ve API için)
        public async Task<List<object>> GetAvailableSlotsAsync(int serviceId, DateTime date)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null) return new List<object>();

            var vets = await _context.Vets
                .Include(v => v.VetServices)
                .Include(v => v.Availabilities)
                .Where(v => v.VetServices.Any(vs => vs.ServiceId == serviceId))
                .ToListAsync();

            var result = new List<object>();

            foreach (var vet in vets)
            {
                var av = vet.Availabilities.FirstOrDefault(a => a.DayOfWeek == date.DayOfWeek);
                if (av == null) continue;

                var slots = new List<string>();
                for (var t = av.StartTime; t.Add(TimeSpan.FromMinutes(service.DurationMinutes)) <= av.EndTime; t = t.Add(TimeSpan.FromMinutes(30)))
                {
                    var slotDateTime = date.Date.Add(t);
                    var check = await CheckAvailabilityAsync(vet.Id, serviceId, slotDateTime);
                    if (check.IsAvailable) slots.Add(t.ToString(@"hh\:mm"));
                }

                if (slots.Any())
                {
                    result.Add(new { VetId = vet.Id, VetName = vet.FullName, AvailableTimes = slots });
                }
            }

            return result;
        }
    }
}