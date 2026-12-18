using System.ComponentModel.DataAnnotations;

namespace VeterinerRandevu.Models.Entities
{
    public class VetAvailability
    {
        public int Id { get; set; }

        public int VetId { get; set; }
        public Vet? Vet { get; set; }

        [Display(Name = "Gün")]
        public DayOfWeek DayOfWeek { get; set; }

        [Display(Name = "Başlangıç Saati")]
        public TimeSpan StartTime { get; set; }

        [Display(Name = "Bitiş Saati")]
        public TimeSpan EndTime { get; set; }
    }
}