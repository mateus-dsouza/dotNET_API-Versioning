namespace OpenSKY.API.Controllers.V3.Responses;

public record WeatherForecastResponse(DateOnly Date, string Location, ForecastResponse[] Forecasts);

public record ForecastResponse(TimeOnly Time, int TemperatureC, int TemperatureF, double TemperatureK, double Wind, string? Summary);
