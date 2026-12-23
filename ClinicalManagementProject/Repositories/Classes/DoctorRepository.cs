using ClinicalManagementProject.Contexts;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicalManagementProject.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
            => await _set.AsNoTracking()
                  .Include(d => d.Clinic)
                  .OrderBy(d => d.FullName)
                  .ToListAsync(ct);

        public Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => _set.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);

        public async Task<IEnumerable<Doctor>> GetByClinicAsync(int clinicId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                        .Include(d => d.Clinic)
                        .Where(d => d.ClinicId == clinicId)
                        .OrderBy(d => d.FullName)
                        .ToListAsync(ct);
    }
}