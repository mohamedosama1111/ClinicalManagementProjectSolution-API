using ClinicalManagementProject.DTOs.Appointments;

namespace ClinicalManagementProject.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default);
        Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);
        Task<bool> CancelAsync(int id, CancellationToken ct = default);
    }
}