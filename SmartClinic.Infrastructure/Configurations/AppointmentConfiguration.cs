using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Domain.Models;

namespace SmartClinic.Infrastructure.Configurations;

public class AppointmentConfiguration
    : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        // =========================
        // Primary Key
        // =========================
        builder.HasKey(a => a.Id);

        // =========================
        // Relationships
        // =========================
        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // Required Fields
        // =========================
        builder.Property(a => a.StartTime)
            .IsRequired();

        builder.Property(a => a.EndTime)
            .IsRequired();

        builder.Property(a => a.Status)
            .IsRequired();

        // =========================
        // Reason
        // =========================
        builder.Property(a => a.Reason)
            .HasMaxLength(500);

        // =========================
        // Notes
        // =========================
        builder.Property(a => a.Notes)
            .HasMaxLength(1000);

        // =========================
        // Soft Delete
        // =========================
        builder.Property(a => a.IsDeleted)
            .HasDefaultValue(false);

        // =========================
        // Performance Indexes
        // =========================

        // Doctor Schedule
        builder.HasIndex(a => new
        {
            a.DoctorId,
            a.StartTime
        });

        // Patient History
        builder.HasIndex(a => new
        {
            a.PatientId,
            a.StartTime
        });

        // Status Filtering
        builder.HasIndex(a => a.Status);
    }
}