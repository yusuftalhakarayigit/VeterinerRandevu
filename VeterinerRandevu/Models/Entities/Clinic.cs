using System.ComponentModel.DataAnnotations;

namespace VeterinerRandevu.Models.Entities
{
    public class Clinic
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Klinik Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Adres")]
        public string Address { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Telefon")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Açılış Saati")]
        public TimeSpan OpeningTime { get; set; } = new TimeSpan(9, 0, 0);

        [Display(Name = "Kapanış Saati")]
        public TimeSpan ClosingTime { get; set; } = new TimeSpan(18, 0, 0);
    }
}