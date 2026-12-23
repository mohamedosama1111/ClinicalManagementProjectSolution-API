using AutoMapper;
using ClinicalManagementProject.DTOs.Appointments;
using ClinicalManagementProject.Entities;
using ClinicalManagementProject.Exceptions;
using ClinicalManagementProject.Repositories.Interfaces;
using ClinicalManagementProject.Services.Interfaces;

namespace ClinicalManagementProject.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public AppointmentService(
            IAppointmentRepository appointmentRepository
            , IDoctorRepository doctorRepository
            , IGenericRepository<Patient> patientRepository
            , IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id, ct);
            if (appointment is null)
                return false;

            if (appointment.Status != Entities.Enums.AppointmentStatus.Scheduled)
                throw new ConflictException($"The appointment is already {appointment.Status} and can not be cancelled");

            if (appointment.StartTime <= DateTime.Now)
                throw new ConflictException($"The appointment has already started and can not be cancelled");

            appointment.Status = Entities.Enums.AppointmentStatus.Cancelled;
            await _appointmentRepository.UpdateAsync(appointment, ct);

            return true;
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(dto.DoctorId, ct)
                ?? throw new BadRequestException($"Doctor with id : {dto.DoctorId} does not exist");

            if (!await _patientRepository.AnyAsync(p => p.Id == dto.PatientId, ct))
                throw new BadRequestException($"Patient with id : {dto.PatientId} does not exist");

            if (!doctor.Clinic.IsActive)
                throw new ConflictException($"Clinic with name : {doctor.Clinic.Name} is not active");

            var end = dto.StartTime.AddMinutes(dto.DurationMinutes);

            if (await _appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))
                throw new ConflictException($"The doctor with id: {dto.DoctorId} already has an appointment at this time");

            // Practice Task 1: No double booking for patients
            if (await _appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct))
                throw new ConflictException($"The patient with id: {dto.PatientId} already has an appointment at this time");

            var appointment = _mapper.Map<Appointment>(dto);

            await _appointmentRepository.AddAsync(appointment, ct);

            return _mapper.Map<AppointmentDto>(await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, ct));
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
            if (appointment is null)
                return null;
            return _mapper.Map<AppointmentDto>(appointment);
        }

        public async Task<IEnumerable<AppointmentDto>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.SearchAsync(query.DoctorId, query.Date, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
    }
}