using AutoMapper;
using ClinicalManagementProject.DTOs.Clinics;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Repositories.Interfaces;
using ClinicalManagementProject.Services.Interfaces;

namespace ClinicalManagementProject.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }
        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            //Check for name duplication [NEXT SESSION]
            var clinic = _mapper.Map<Clinic>(dto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;
            return result;
        }
        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            _mapper.Map(dto, clinic);
            await _clinicRepository.UpdateAsync(clinic, ct);
            return true;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;
            await _clinicRepository.UpdateAsync(clinic, ct);
            return true;
        }
    }
}