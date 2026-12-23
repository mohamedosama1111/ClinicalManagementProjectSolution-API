using ClinicalManagementProject.DTOs.Patients;
using FluentValidation;

namespace ClinicalManagementProject.Validators.Patients
{
    public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
    {
        //Why we write validation rules inside ctor
        //ASP .NET Core --> create instance --> exec logic inside ctor
        public CreatePatientDtoValidator()
        {
            //pattern --> fluent interface pattern [same as Builder design pattern]

            RuleFor(p => p.FullName).NotEmpty().Length(3, 100);

            RuleFor(p => p.Phone).NotEmpty()
                .Matches(@"^(010|011|012|015)\d{8}$")
                .WithMessage("Enter a valid Egyptian mobile number");

            RuleFor(p => p.Email) //Email not sent --> ignore
                .EmailAddress()
                .When(p => !string.IsNullOrWhiteSpace(p.Email));
            //When allows us to exec validation rules only when condition satistied

            RuleFor(p => p.DateOfBirth)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage($"Date of birth must be in past or today");

            RuleFor(p => p.Gender)
                .IsInEnum();
            //check that the supplied value belongs to the defined enum members [1,2]
        }
    }
}