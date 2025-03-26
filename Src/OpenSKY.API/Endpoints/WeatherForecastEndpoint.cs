using System.Net.Mime;
using OpenSKY.API.Infrastructure.APIVersioning;
using OpenSKY.API.Services;

namespace OpenSKY.API.Endpoints;

public static class WeatherForecastEndpoint
{
    public static WebApplication MapWeatherForecastEndpoints(this WebApplication app)
    {
        var api = app
            .NewVersionedApi("WeatherForecast")
            .WithTags("Minimal");

        var groupV1 = api
            .MapGroup("/api/v{version:apiVersion}/minimal/weather-forecast")
            .HasApiVersion(ApiVersionConstants.V1);
        var groupV2 = api
            .MapGroup("/api/v{version:apiVersion}/minimal/weather-forecast")
            .HasDeprecatedApiVersion(ApiVersionConstants.V1)
            .HasApiVersion(ApiVersionConstants.V2);
        var groupV3 = api
            .MapGroup("/api/v{version:apiVersion}/minimal/weather-forecast")
            .HasApiVersion(ApiVersionConstants.V3);

        groupV1.MapV1();
        groupV2.MapV2();
        groupV3.MapV3();

        return app;
    }

    public static void MapV1(this IEndpointRouteBuilder builder)
        => builder.MapGet("/", async (IWeatherForecastService service) =>
        {
            return Results.Ok(await service.GetForecastsAsync());
        })
        .Produces<WeatherForecast>(StatusCodes.Status200OK, MediaTypeNames.Application.Json);

    public static void MapV2(this IEndpointRouteBuilder builder)
        => builder.MapGet("/", async (int days, IWeatherForecastService service) =>
        {
            return Results.Ok(await service.GetForecastsAsync(days));
        })
        .Produces<WeatherForecastDetail>(StatusCodes.Status200OK, MediaTypeNames.Application.Json);

    public static void MapV3(this IEndpointRouteBuilder builder)
        => builder.MapGet("/", async (int days, string location, IWeatherForecastService service) =>
        {
            return Results.Ok(await service.GetForecastsAsync(days, location));
        })
        .Produces<WeatherForecastLocation>(StatusCodes.Status200OK, MediaTypeNames.Application.Json);
}
