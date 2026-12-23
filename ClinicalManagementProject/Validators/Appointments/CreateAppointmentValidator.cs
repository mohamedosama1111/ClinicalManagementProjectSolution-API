using ClinicalManagementProject.DTOs.Appointments;
using FluentValidation;

namespace ClinicalManagementProject.Validators.Appointments
{
    public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDto>
    {
        private static readonly int[] AllowedDurations = [15, 30, 45, 60];

        public CreateAppointmentValidator()
        {
            RuleFor(a => a.PatientId).GreaterThan(0);
            RuleFor(a => a.DoctorId).GreaterThan(0);

            RuleFor(a => a.StartTime)
                .GreaterThan(_ => DateTime.Now)
                .WithMessage($"The appointment must start in the future");

            RuleFor(a => a.DurationMinutes)
                .Must(d => AllowedDurations.Contains(d))
                .WithMessage($"The duration must be 15 , 30 , 45 , 60 mins");
        }
    }
}