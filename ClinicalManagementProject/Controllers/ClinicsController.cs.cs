using ClinicalManagementProject.DTOs.Clinics;
using ClinicalManagementProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicsController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }
        #region Reponse doc
        //[ProducesResponseType] is a attribute to document the expected response types

        #endregion

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //GET : BaseUrl/api/Clinics
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        => Ok(await _clinicService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //[HttpGet(Name ="Test")] //internal label used to generate links from code
        //GET : BaseUrl/api/Clinics/id
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            return clinic is null ? NotFound() : Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        //[ProducesResponseType<ClinicDto>(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        //POST : BaseUrl/api/Clinics
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(dto, ct);
            //201 created
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        //PUT : BaseUrl/api/Clinics/id
        public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct)
        {
            return await _clinicService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]

        //PATCH : BaseUrl/api/Clinics/id/status
        public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct)
            => await _clinicService.ChangeStatusAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //DELETE : BaseUrl/api/Clinics/id
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
            => await _clinicService.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}