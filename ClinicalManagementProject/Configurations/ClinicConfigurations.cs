using ClinicalManagementProject.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicalManagementProject.Configurations
{
    public class ClinicConfigurations : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.Name).IsUnique();
            builder.Property(c => c.Speciality).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Location).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Phone).IsRequired().HasMaxLength(20);
        }
    }
}