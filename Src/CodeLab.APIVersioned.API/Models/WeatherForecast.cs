using Asp.Versioning;

namespace CodeLab.APIVersioned.API.Models;

public sealed record WeatherForecast(DateOnly Date, int TemperatureC, string Summary)
{
    [VisibleInApiVersion("2.0")]
    public string Location { get; init; } = "N/A";
    /// <summary>
    /// Temperature Fahrenheit: (0 °C × 9/5) + 32 = 32 °F
    /// </summary>
    /// <remarks>Visible in API version 3.0</remarks>
    [VisibleInApiVersion("3.0")]
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    /// <summary>
    /// Temperature Kelvin: 0 °C + 273,15 = 273,15 K
    /// </summary>
    /// <remarks>Visible in API version 3.0</remarks>
    [VisibleInApiVersion("3.0")]
    public double TemperatureK => TemperatureC + 273.15;
}