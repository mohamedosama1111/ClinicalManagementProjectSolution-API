using ClinicalManagementProject.Contexts;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Entities.Enums;
using ClinicalManagementProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicalManagementProject.Repositories.Classes
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ClinicDbContext dbContext) : base(dbContext)
        {

        }

        public Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(
                a => a.DoctorId == doctorId
                && a.Status == AppointmentStatus.Scheduled
                && a.StartTime < end
                && start < a.EndTime
                , ct
                );
        }

        public Task<bool> HasPatientOverlapAsync(int patientId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return _set.AnyAsync(
                a => a.PatientId == patientId
                && a.Status == AppointmentStatus.Scheduled
                && a.StartTime < end
                && start < a.EndTime
                , ct
                );
        }

        public Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
            return _set.Include(a => a.Patient)
                 .Include(a => a.Doctor).ThenInclude(d => d.Clinic)
                 .FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId, CancellationToken ct = default)
        {
            return await _set.Include(a => a.Patient)
                .Include(a => a.Doctor).ThenInclude(d => d.Clinic)
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .OrderBy(a => a.StartTime)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query = _set.Include(a => a.Patient)
                .Include(a => a.Doctor).ThenInclude(d => d.Clinic).AsNoTracking();

            if (doctorId is not null)
                query = query.Where(a => a.DoctorId == doctorId);

            if (date is not null)
            {
                var from = date.Value.ToDateTime(TimeOnly.MinValue);
                var to = from.AddDays(1);

                query = query.Where(a => a.StartTime >= from && a.StartTime < to);
            }

            return await query.OrderBy(a => a.StartTime).ToListAsync(ct);
        }
    }
}