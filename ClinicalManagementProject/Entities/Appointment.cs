using ClinicalManagementProject.Entities.Enums;

namespace ClinicalManagementProject.Entities
{
    public class Appointment : BaseEntity
    {
        //1-M
        //One patient can have many appoitnments
        //One appointment assigned to one patient
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        //1-M
        //One DR can have many appointments
        //One appointment assigend to one DR
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    }
}