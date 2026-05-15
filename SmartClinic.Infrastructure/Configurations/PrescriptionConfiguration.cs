using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartClinic.Domain.Models;

namespace SmartClinic.Infrastructure.Configurations;

public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescriptions>
{
    public void Configure(EntityTypeBuilder<Prescriptions> builder)
    {
        builder.ToTable("Prescriptions");

        builder.HasKey(p => p.Id);

        builder.HasOne(p => p.MedicalRecord)
               .WithMany(m => m.Prescriptions)
               .HasForeignKey(p => p.MedicalRecordId);
    }
}