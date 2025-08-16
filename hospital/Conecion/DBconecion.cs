using hospital.model;
using Microsoft.EntityFrameworkCore;

namespace Hospital.dbcontext
{
    public class ClinicaContext : DbContext
    {
        public ClinicaContext() { }

        public ClinicaContext(DbContextOptions<ClinicaContext> options) : base(options)
        {
        }

        public DbSet<Doctor> Doctores { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Historial> Historiales { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=DESKTOP-I2E36T3;Database=hospital2.0;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Historial>()
                .HasKey(h => h.ID);

            modelBuilder.Entity<Historial>()
                .HasOne<Cita>()
                .WithMany()
                .HasForeignKey(h => h.CitaID)
                .OnDelete(DeleteBehavior.Cascade); 

            modelBuilder.Entity<Historial>()
                .HasOne<Paciente>()
                .WithMany()
                .HasForeignKey(h => h.PacienteID)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<Historial>()
                .HasOne<Doctor>()
                .WithMany()
                .HasForeignKey(h => h.DoctorID)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
