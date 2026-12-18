using System.ComponentModel.DataAnnotations;

namespace VeterinerRandevu.Models.Entities
{
    public class VaccineRecord
    {
        public int Id { get; set; }

        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string VaccineName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Yapıldığı Tarih")]
        public DateTime DateAdministered { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Bir Sonraki Doz Tarihi")]
        public DateTime? NextDueDate { get; set; }

        [StringLength(250)]
        [Display(Name = "Notlar")]
        public string? Notes { get; set; }
    }
}