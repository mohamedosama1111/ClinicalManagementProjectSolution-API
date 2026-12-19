using ClinicalManagementProject.DTOs.Doctors;

namespace ClinicalManagementProject.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id, UpdateDoctorStatusDto dto, CancellationToken ct = default);
    }
}