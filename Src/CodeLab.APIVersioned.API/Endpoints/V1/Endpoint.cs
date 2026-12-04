using CodeLab.APIVersioned.API.Helpers;
using CodeLab.APIVersioned.API.Models;

namespace CodeLab.APIVersioned.API.Endpoints.V1;

public static class Endpoint
{
    public static void Map(this IEndpointRouteBuilder builder)
    {
        builder.MapGet("/", GetWeatherForecast)
            .WithSummary("Gets the weather forecast for the next 5 days.")
            .WithDescription("Retrieves the weather forecast for the upcoming 5 days.")
            .Produces<IEnumerable<WeatherForecast>>();
    }

    private static async ValueTask<IResult> GetWeatherForecast()
    {
        await Task.Yield();

        var forecasts = Enumerable
            .Range(1, 5)
            .Select(index =>
            {
                var temperatureInCelsius = Random.Shared.Next(-10, 45);

                return new WeatherForecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    temperatureInCelsius,
                    WeatherForecastSummary.ByTemperature(temperatureInCelsius));
            });

        return TypedResults.Ok(forecasts);
    }
}
