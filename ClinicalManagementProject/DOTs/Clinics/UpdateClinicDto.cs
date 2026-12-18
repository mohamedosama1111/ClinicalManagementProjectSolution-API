namespace ClinicalManagementProject.DTOs.Clinics
{
    public class UpdateClinicDto
    {
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
    }
}