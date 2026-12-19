using System.ComponentModel.DataAnnotations;

namespace ClinicalManagementProject.DTOs.Doctors
{
    public class UpdateDoctorDto
    {
        [Required(ErrorMessage = "FullName is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "FullName must be between 3 and 100 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Speciality is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Speciality must be between 3 and 100 characters")]
        public string Speciality { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Phone must be between 8 and 20 characters")]
        [RegularExpression(@"^\+?[0-9\s\-()]+$", ErrorMessage = "Phone format is invalid")]
        public string Phone { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Email format is invalid")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
        public string? Email { get; set; }

        [Range(0, 60, ErrorMessage = "YearsOfExperience must be between 0 and 60")]
        public int YearsOfExperience { get; set; }

        [Range(0, 100000, ErrorMessage = "ConsultationFee must be between 0 and 100000")]
        public decimal ConsultationFee { get; set; }
    }
}