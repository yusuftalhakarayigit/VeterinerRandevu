namespace VeterinerRandevu.Models.Entities
{
    public class VetServiceItem
    {
        public int VetId { get; set; }
        public Vet Vet { get; set; } = null!;

        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}