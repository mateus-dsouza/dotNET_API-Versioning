using System.Net.Mime;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using OpenSKY.API.Controllers.V1.Responses;
using OpenSKY.API.Services;

namespace OpenSKY.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0", Deprecated = true)]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Consumes(MediaTypeNames.Application.Json)]
[Tags("Controller")]
public class WeatherForecastController : ControllerBase
{
    private readonly IWeatherForecastService _weatherForecastService;

    public WeatherForecastController(IWeatherForecastService weatherForecastService)
    {
        _weatherForecastService = weatherForecastService;
    }

    [HttpGet]
    [ProducesResponseType<List<WeatherForecast>>(StatusCodes.Status200OK)]
    public async ValueTask<IActionResult> GetWeatherForecast()
    {
        var forecasts = await _weatherForecastService.GetForecastsAsync();

        return Ok(forecasts
            .Select(f => new WeatherForecastResponse(f.Date, f.TemperatureC, f.Summary)));
    }
}
