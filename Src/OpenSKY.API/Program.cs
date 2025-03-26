using OpenSKY.API.Endpoints;
using OpenSKY.API.Infrastructure.APIVersioning;
using OpenSKY.API.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IWeatherForecastService, WeatherForecastService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails()
    .AddEndpointsApiExplorer()
    .AddVersioning();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapWeatherForecastEndpoints();

app.Run();
