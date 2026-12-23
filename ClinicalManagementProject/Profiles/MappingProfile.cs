using AutoMapper;
using ClinicalManagementProject.DTOs.Appointments;
using ClinicalManagementProject.DTOs.Clinics;
using ClinicalManagementProject.DTOs.Doctors;
using ClinicalManagementProject.DTOs.Patients;
using ClinicalManagementProject.Entities;

namespace ClinicalManagementProject.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
            MapPatients();
            MapDoctors();
            MapAppointments();
        }

        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

        private void MapPatients()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }

        private void MapDoctors()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }

        private void MapAppointments()
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Doctor.Clinic.Name))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FullName));

            CreateMap<CreateAppointmentDto, Appointment>()
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)));
        }
    }
}