namespace ClinicalManagementProject.DTOs.Appointments
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = default!;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = default!;
        public string ClinicName { get; set; } = default!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = default!;
    }
}