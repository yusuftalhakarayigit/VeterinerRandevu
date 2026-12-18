using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerRandevu.Models.Entities
{
    public enum AppointmentStatus
    {
        Bekliyor,
        Onaylandi,
        Reddedildi,
        Tamamlandi,
        IptalEdildi
    }

    public class Appointment
    {
        public int Id { get; set; }

        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        public int ServiceId { get; set; }
        public Service? Service { get; set; }

        public int VetId { get; set; }
        public Vet? Vet { get; set; }

        [Required]
        public string OwnerId { get; set; } = string.Empty;
        public IdentityUser? Owner { get; set; }

        [Display(Name = "Randevu Tarihi ve Saati")]
        public DateTime AppointmentDate { get; set; }

        [Display(Name = "Süre (Dakika)")]
        public int DurationMinutes { get; set; }

        [Display(Name = "Ücret (TL)")]
        public decimal Price { get; set; }

        [Display(Name = "Durum")]
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Bekliyor;

        [StringLength(500)]
        [Display(Name = "Muayene Notu")]
        public string? ExaminationNote { get; set; }
    }
}