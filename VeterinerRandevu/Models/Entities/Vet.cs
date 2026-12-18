using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerRandevu.Models.Entities
{
    public class Vet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Uzmanlık Alanı")]
        public string Specialty { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string? Phone { get; set; }

        // Veterinerin giriş yapabilmesi için Identity kullanıcısına bağlanır
        public string? UserId { get; set; }
        public IdentityUser? User { get; set; }

        public ICollection<VetServiceItem> VetServices { get; set; } = new List<VetServiceItem>();
        public ICollection<VetAvailability> Availabilities { get; set; } = new List<VetAvailability>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}