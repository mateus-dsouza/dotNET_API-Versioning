namespace OpenSKY.API.Controllers.V1.Responses;

public record WeatherForecastResponse(DateOnly Date, int TemperatureC, string? Summary);
