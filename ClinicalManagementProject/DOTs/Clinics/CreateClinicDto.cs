using System.ComponentModel.DataAnnotations;

namespace ClinicalManagementProject.DTOs.Clinics
{
    public class CreateClinicDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Speciality is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Speciality must be between 3 and 100 characters")]
        public string Speciality { get; set; } = null!;

        [Required(ErrorMessage = "Location is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Location must be between 3 and 200 characters")]
        public string Location { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Phone must be between 8 and 20 characters")]
        [RegularExpression(@"^\+?[0-9\s\-()]+$", ErrorMessage = "Phone format is invalid")]
        public string Phone { get; set; } = null!;
    }
}