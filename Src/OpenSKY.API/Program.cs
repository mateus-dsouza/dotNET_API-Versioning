using OpenSKY.API.Infrastructure.APIVersioning;
using OpenSKY.API.Infrastructure.OpenAPI;
using OpenSKY.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IWeatherForecastService, WeatherForecastService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddVersioning();
builder.Services.AddOpenAPI();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenAPI();
}

app.UseHttpsRedirection();
app.MapControllers();

// app.MapGet("/weatherforecast", () =>
// {

// })
// .WithName("GetWeatherForecast")
// .WithOpenApi();

app.Run();
