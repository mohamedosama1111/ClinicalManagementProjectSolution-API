using AutoMapper;
using ClinicalManagementProject.DTOs.Doctors;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Entities.Enums;
using ClinicalManagementProject.Exceptions;
using ClinicalManagementProject.Repositories.Interfaces;
using ClinicalManagementProject.Services.Interfaces;

namespace ClinicalManagementProject.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository,
            IGenericRepository<Clinic> clinicRepository,
            IAppointmentRepository appointmentRepository,
            IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _appointmentRepository = appointmentRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);
            if (doctor is null) return null;
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<IEnumerable<DoctorDto>?> GetByClinicAsync(int clinicId, CancellationToken ct = default)
        {
            if (!await _clinicRepository.AnyAsync(c => c.Id == clinicId, ct))
                return null;

            return _mapper.Map<IEnumerable<DoctorDto>>(await _doctorRepository.GetByClinicAsync(clinicId, ct));
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            await ValidateAsync(dto.Email, dto.Phone, dto.ClinicId, null, ct);

            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);

            return _mapper.Map<DoctorDto>(await _doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct));
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            await ValidateAsync(dto.Email, dto.Phone, dto.ClinicId, id, ct);

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            // Practice Task 4: A doctor with upcoming appointments can't be removed
            if (await _appointmentRepository.AnyAsync(
                a => a.DoctorId == id
                && a.Status == AppointmentStatus.Scheduled
                && a.StartTime > DateTime.Now, ct))
                throw new ConflictException($"Doctor with id : {id} has upcoming appointments and can not be deleted");

            await _doctorRepository.DeleteAsync(doctor, ct);
            return true;
        }

        private async Task ValidateAsync(string email, string phone, int clinicId, int? doctorId, CancellationToken ct)
        {
            if (!await _clinicRepository.AnyAsync(c => c.Id == clinicId, ct))
                throw new BadRequestException($"Clinic with id : {clinicId} does not exist");

            if (await _doctorRepository.AnyAsync(d => d.Email == email && (doctorId == null || d.Id != doctorId), ct))
                throw new ConflictException($"A doctor with the email : {email} already exists");

            if (await _doctorRepository.AnyAsync(d => d.Phone == phone && (doctorId == null || d.Id != doctorId), ct))
                throw new ConflictException($"A doctor with the phone : {phone} already exists");
        }
    }
}