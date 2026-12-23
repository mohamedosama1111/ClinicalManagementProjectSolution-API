namespace ClinicalManagementProject.DTOs.Appointments
{
    public class AppointmentQueryParameters
    {
        public int? DoctorId { get; set; }
        public DateOnly? Date { get; set; }
    }
}