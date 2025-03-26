using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using OpenSKY.API.Controllers.V2.Responses;
using OpenSKY.API.Services;

namespace OpenSKY.API.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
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
