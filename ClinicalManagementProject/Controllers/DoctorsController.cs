using ClinicalManagementProject.DTOs.Doctors;
using ClinicalManagementProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //GET : BaseUrl/api/Doctors
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        => Ok(await _doctorService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //GET : BaseUrl/api/Doctors/id
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        //POST : BaseUrl/api/Doctors
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        //PUT : BaseUrl/api/Doctors/id
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            return await _doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        //PATCH : BaseUrl/api/Doctors/id/status
        public async Task<IActionResult> ChangeStatus(int id, UpdateDoctorStatusDto dto, CancellationToken ct)
            => await _doctorService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //DELETE : BaseUrl/api/Doctors/id
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
            => await _doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}