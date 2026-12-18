using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerRandevu.Models.Entities
{
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(60)]
        [Display(Name = "Ad")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür (Kedi, Köpek vb.)")]
        public string Species { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Irk")]
        public string? Breed { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime BirthDate { get; set; }

        [Range(0.1, 200, ErrorMessage = "Geçerli bir kilo giriniz.")]
        [Display(Name = "Kilo (kg)")]
        public double WeightKg { get; set; }

        [Display(Name = "Fotoğraf Yolu")]
        public string? PhotoUrl { get; set; }

        // Hayvan sahibi (IDOR koruması bu alan üzerinden yapılacak)
        [Required]
        public string OwnerId { get; set; } = string.Empty;
        public IdentityUser? Owner { get; set; }

        public ICollection<VaccineRecord> Vaccines { get; set; } = new List<VaccineRecord>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}