using ClinicalManagementProject.DTOs.Appointments;
using ClinicalManagementProject.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementProject.Controllers
{
    public class AppointmentsController : ApiBaseController
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IValidator<CreateAppointmentDto> _createValidator;

        public AppointmentsController(IAppointmentService appointmentService,
            IValidator<CreateAppointmentDto> createValidator)
        {
            _appointmentService = appointmentService;
            _createValidator = createValidator;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AppointmentDto>))]
        //GET : BaseUrl/api/Appointments?doctorId=&date=
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> Search([FromQuery] AppointmentQueryParameters query, CancellationToken ct)
            => Ok(await _appointmentService.SearchAsync(query, ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AppointmentDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
        //GET : BaseUrl/api/Appointments/id
        public async Task<ActionResult<AppointmentDto>> GetById(int id, CancellationToken ct)
        {
            var appointment = await _appointmentService.GetByIdAsync(id, ct);
            return appointment is null ? NotFound() : Ok(appointment);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(AppointmentDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
        [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
        //POST : BaseUrl/api/Appointments
        public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentDto dto, CancellationToken ct)
        {
            var result = await _createValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));

            var appointment = await _appointmentService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
        }

        [HttpPost("{id:int}/cancel")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
        //POST : BaseUrl/api/Appointments/id/cancel
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
            => await _appointmentService.CancelAsync(id, ct) ? NoContent() : NotFound();
    }
}