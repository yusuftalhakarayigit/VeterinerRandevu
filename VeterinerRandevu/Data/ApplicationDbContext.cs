using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerRandevu.Models.Entities;

namespace VeterinerRandevu.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Clinic> Clinics => Set<Clinic>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Vet> Vets => Set<Vet>();
        public DbSet<VetServiceItem> VetServiceItems => Set<VetServiceItem>();
        public DbSet<VetAvailability> VetAvailabilities => Set<VetAvailability>();
        public DbSet<Pet> Pets => Set<Pet>();
        public DbSet<VaccineRecord> VaccineRecords => Set<VaccineRecord>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Çoka-çok ilişki (Vet <-> Service) birleşik anahtarı
            builder.Entity<VetServiceItem>()
                .HasKey(vs => new { vs.VetId, vs.ServiceId });

            builder.Entity<VetServiceItem>()
                .HasOne(vs => vs.Vet)
                .WithMany(v => v.VetServices)
                .HasForeignKey(vs => vs.VetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<VetServiceItem>()
                .HasOne(vs => vs.Service)
                .WithMany(s => s.VetServices)
                .HasForeignKey(vs => vs.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            // Randevu silinirken zincirleme silme hatası olmaması için
            builder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Vet)
                .WithMany(v => v.Appointments)
                .HasForeignKey(a => a.VetId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}