using System.ComponentModel.DataAnnotations;

namespace VeterinerRandevu.Models.Entities
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hizmet Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Range(10, 480, ErrorMessage = "Süre 10 ile 480 dakika arasında olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int DurationMinutes { get; set; }

        [Range(0, 100000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        [Display(Name = "Ücret (TL)")]
        public decimal Price { get; set; }

        public ICollection<VetServiceItem> VetServices { get; set; } = new List<VetServiceItem>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}