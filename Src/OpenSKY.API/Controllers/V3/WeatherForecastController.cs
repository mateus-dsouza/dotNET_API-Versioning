using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using OpenSKY.API.Controllers.V3.Responses;
using OpenSKY.API.Services;

namespace OpenSKY.API.Controllers.V3;

[ApiController]
[ApiVersion("3.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Tags("Controller")]
public class WeatherForecastController : ControllerBase
{
    private readonly IWeatherForecastService _weatherForecastService;

    public WeatherForecastController(IWeatherForecastService weatherForecastService)
    {
        _weatherForecastService = weatherForecastService;
    }

    [HttpGet("{location}/{days:int}")]
    [ProducesResponseType<List<WeatherForecast>>(StatusCodes.Status200OK)]
    public async ValueTask<IActionResult> GetWeatherForecast(string location, int days)
    {
        var forecasts = await _weatherForecastService.GetForecastsAsync(days, location);

        return Ok(forecasts
            .Select(wf => new WeatherForecastResponse(
                wf.Date,
                wf.Location,
                wf.Forecasts
                    .Select(f => new ForecastResponse(
                        f.Time,
                        f.TemperatureC,
                        f.TemperatureF,
                        f.TemperatureK,
                        f.Wind,
                        f.Summary))
                    .ToArray())));
    }
}
