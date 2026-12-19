using ClinicalManagementProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicalManagementProject.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Speciality).IsRequired().HasMaxLength(100);
            builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(d => d.Phone).IsUnique();
            builder.Property(d => d.Email).HasMaxLength(100);
            builder.Property(d => d.ConsultationFee).HasColumnType("decimal(18,2)");
        }
    }
}