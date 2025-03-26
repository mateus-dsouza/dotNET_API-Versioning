namespace OpenSKY.API.Services;

public sealed class WeatherForecastService : IWeatherForecastService
{
    private readonly string[] _summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

    [Obsolete]
    public ValueTask<List<WeatherForecast>> GetForecastsAsync()
    {
        var forecasts = Enumerable.Range(1, 5)
            .Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    _summaries[Random.Shared.Next(_summaries.Length)]
                ))
            .ToList();

        return ValueTask.FromResult(forecasts);
    }

    public ValueTask<List<WeatherForecastDetail>> GetForecastsAsync(int days)
    {
        var forecasts = Enumerable.Range(1, days).Select(index =>
        {
            var dateTime = DateTime.Now.Date.AddDays(index);

            return new WeatherForecastDetail
            (
                DateOnly.FromDateTime(dateTime),
                Enumerable.Range(0, 24)
                    .Select(index =>
                        new Forecast(
                            TimeOnly.FromDateTime(dateTime).AddHours(index),
                            Random.Shared.Next(-20, 55),
                            Random.Shared.Next(5, 35),
                            _summaries[Random.Shared.Next(_summaries.Length)]))
                    .ToArray()
            );
        })
        .ToList();

        return ValueTask.FromResult(forecasts);
    }

    public ValueTask<List<WeatherForecastLocation>> GetForecastsAsync(int days, string location)
    {
        var forecasts = Enumerable.Range(1, days).Select(index =>
        {
            var dateTime = DateTime.Now.Date.AddDays(index);

            return new WeatherForecastLocation
            (
                DateOnly.FromDateTime(dateTime),
                location,
                Enumerable.Range(0, 24)
                    .Select(index =>
                        new Forecast(
                            TimeOnly.FromDateTime(dateTime).AddHours(index),
                            Random.Shared.Next(-20, 55),
                            Random.Shared.Next(5, 35),
                            _summaries[Random.Shared.Next(_summaries.Length)]))
                    .ToArray()
            );
        })
        .ToList();

        return ValueTask.FromResult(forecasts);
    }
}

public sealed record WeatherForecast(DateOnly Date, int TemperatureC, string Summary);

public sealed record WeatherForecastDetail(DateOnly Date, Forecast[] Forecasts);

public sealed record WeatherForecastLocation(DateOnly Date, string Location, Forecast[] Forecasts);

public sealed record Forecast(TimeOnly Time, int TemperatureC, double Wind, string? Summary)
{
    /// <summary>
    /// Temperature Fahrenheit: (0 °C × 9/5) + 32 = 32 °F
    /// </summary>
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    /// <summary>
    /// Temperature Kelvin: 0 °C + 273,15 = 273,15 K
    /// </summary>
    public double TemperatureK => TemperatureC + 273.15;
}
