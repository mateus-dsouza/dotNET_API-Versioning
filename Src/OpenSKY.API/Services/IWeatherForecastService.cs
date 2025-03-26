namespace OpenSKY.API.Services;

public interface IWeatherForecastService
{
    [Obsolete]
    ValueTask<List<WeatherForecast>> GetForecastsAsync();
    ValueTask<List<WeatherForecastDetail>> GetForecastsAsync(int days);
    ValueTask<List<WeatherForecastLocation>> GetForecastsAsync(int days, string location);
}
