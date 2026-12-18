using Microsoft.AspNetCore.Mvc;

namespace ClinicalManagementProject.Controllers
{
    [ApiController]
    /*
      1] Tell .NET --> Controller is used for web APIs
      2] automatically validates incoming dtos using validation attributes
      3] return 400 bad request [model is invalid]
      4] require attribute routing [Route] , [HttpGet] ,...
      5] allow clients to send files using multipart/form-data
*/

    /*
     //Define the url for all apis inside this controller
     // baseurl/api/WeatherForecast
     //Usually add api/ before controller name
    */
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}

#region Return type of api
/*
 -- IActionResult :
 --> represent an http response
 --> allow the action to return different result types
 --> return View() , Ok() , NotFound()
 --> Commonly used in MVC
 --> can also be used in web API

 -- ActionResult<T>
 --> allows the endpoint to return an object of type T directly
 --> or an http response Ok() , BadRequest()
 --> Helps swagger to understand the expected response
 --> Commonly used in web API
 --> Task <ActionResult<ClinicDot>>
 */
#endregion
