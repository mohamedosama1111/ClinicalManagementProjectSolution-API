using AutoMapper;
using ClinicalManagementProject.DTOs.Doctors;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Repositories.Interfaces;
using ClinicalManagementProject.Services.Interfaces;

namespace ClinicalManagementProject.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;
            return result;
        }
        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateDoctorStatusDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            doctor.IsActive = dto.IsActive;
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }
    }
}