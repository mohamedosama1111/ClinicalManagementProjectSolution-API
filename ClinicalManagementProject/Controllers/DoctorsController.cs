using ClinicalManagementProject.DTOs.Doctors;
using ClinicalManagementProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementProject.Controllers
{
    public class DoctorsController : ApiBaseController
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<DoctorDto>))]
        //[GET] BaseUrl/api/Doctors
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
            => Ok(await _doctorService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DoctorDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
        //[GET] BaseUrl/api/Doctors/{id}
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(DoctorDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
        [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
        //[POST] BaseUrl/api/Doctors
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
        [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
        //[PUT] BaseUrl/api/Doctors/{id}
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
            => await _doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
        //[DELETE] BaseUrl/api/Doctors/{id}
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
            => await _doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}