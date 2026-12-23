using AutoMapper;
using ClinicalManagementProject.DTOs.Appointments;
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
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IMapper _mapper;

        public PatientService(IGenericRepository<Patient> patientRepository,
            IAppointmentRepository appointmentRepository,
            IMapper mapper)
        {
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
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
            var patient = await _patientRepository.GetByIdAsync(id, ct);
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
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if (patient is null)
                return false;

            // Practice Task 3: A patient with appointments can't be removed
            if (await _appointmentRepository.AnyAsync(a => a.PatientId == id, ct))
                throw new ConflictException($"Patient with id : {id} has appointments and can not be deleted");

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
            var patient = await _patientRepository.GetByIdAsync(id, ct);
            if (patient is null)
                return null;

            return _mapper.Map<PatientDto>(patient);
        }

        // Practice Task 2: Patient history
        public async Task<IEnumerable<AppointmentDto>?> GetAppointmentsAsync(int id, CancellationToken ct = default)
        {
            if (!await _patientRepository.AnyAsync(p => p.Id == id, ct))
                return null;

            var appointments = await _appointmentRepository.GetByPatientAsync(id, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
    }
}