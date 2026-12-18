using AutoMapper;
using ClinicalManagementProject.DTOs.Clinics;
using ClinicalManagementProject.Entities;

namespace ClinicalManagementProject.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
        }
        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
    }
}