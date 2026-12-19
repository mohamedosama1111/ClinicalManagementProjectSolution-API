using AutoMapper;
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
            CreateMap<Doctor, DoctorDto>();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}