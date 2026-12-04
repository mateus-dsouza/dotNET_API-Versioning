namespace CodeLab.APIVersioned.API.Helpers;

public static class WeatherForecastSummary
{
    public static string ByTemperature(int temperatureC) => temperatureC switch
    {
        < 0 => "Freezing",
        < 10 => "Bracing",
        < 20 => "Mild",
        < 30 => "Warm",
        _ => "Hot"
    };
}