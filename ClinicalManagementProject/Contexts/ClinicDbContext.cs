using ClinicalManagementProject.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicalManagementProject.Contexts
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DbSets
        public DbSet<Clinic> Clinics { get; set; }
        #endregion
    }
}