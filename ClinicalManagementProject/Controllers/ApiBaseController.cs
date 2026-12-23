using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace ClinicalManagementProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ApiBaseController : ControllerBase
    {
        [NonAction]
        public ModelStateDictionary ToModelState(FluentValidation.Results.ValidationResult result)
        {
            var modelStateDictionary = new ModelStateDictionary();
            foreach (var error in result.Errors)
                modelStateDictionary.AddModelError(error.PropertyName, error.ErrorMessage);

            return modelStateDictionary;
        }
    }
}