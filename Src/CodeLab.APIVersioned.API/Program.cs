using CodeLab.APIVersioned.API.Endpoints;
using CodeLab.APIVersioned.API.Infrastructure.APIVersioning;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddProblemDetails()
    .AddApiVersioning()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    })
    .AddOpenApi(options => options.Document.AddScalarTransformers());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();
    app.MapScalarApiReference("/", options =>
    {
        options.WithTitle("CodeLab.APIVersioned.API");

        foreach (var apiVersion in APIVersions.AsList())
        {
            var documentName = $"v{apiVersion.MajorVersion}";

            options.AddDocument(documentName, documentName);
        }
    });
}

app.UseHttpsRedirection();
app.EndpointsBuild();

app.Run();
