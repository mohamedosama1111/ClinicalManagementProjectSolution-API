namespace ClinicalManagementProject.DTOs.Clinics
{
    public class CreateClinicDto
    {
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
    }
}