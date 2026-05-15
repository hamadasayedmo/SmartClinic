using Microsoft.EntityFrameworkCore;
using SmartClinic.Domain.Models;

namespace SmartClinic.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();

    public DbSet<Prescriptions> Prescriptions => Set<Prescriptions>();

    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasQueryFilter(x => !x.IsDeleted);

        modelBuilder.Entity<Patient>()
        .HasOne(p => p.User)
        .WithOne()
        .HasForeignKey<Patient>(p => p.UserId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}