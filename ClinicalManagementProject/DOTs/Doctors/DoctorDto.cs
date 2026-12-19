namespace ClinicalManagementProject.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public int YearsOfExperience { get; set; }
        public decimal ConsultationFee { get; set; }
        public bool IsActive { get; set; }
    }
}