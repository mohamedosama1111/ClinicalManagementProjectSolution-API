using AutoMapper;
using ClinicalManagementProject.DTOs.Patients;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Exceptions;
using ClinicalManagementProject.Repositories.Interfaces;
using ClinicalManagementProject.Services.Interfaces;

namespace ClinicalManagementProject.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public PatientService(IGenericRepository<Patient> patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }
        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"A patient with the phone : {dto.Phone} already exists");

            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient, ct);
            return _mapper.Map<PatientDto>(patient);
        }
        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient is null)
                return false;
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, ct))
                throw new ConflictException($"A patient with the phone : {dto.Phone} already exists");

            _mapper.Map(dto, patient);
            await _patientRepository.UpdateAsync(patient, ct);
            return true;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient is null)
                return false;

            await _patientRepository.DeleteAsync(patient, ct);
            return true;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient is null)
                return null;

            return _mapper.Map<PatientDto>(patient);
        }
    }
}