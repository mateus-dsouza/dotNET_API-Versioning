using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Asp.Versioning.Conventions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Scalar.AspNetCore;

namespace OpenSKY.API.Infrastructure.APIVersioning;

public static class APIVersioningExtensions
{
    public static IServiceCollection AddVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = ApiVersionConstants.V1; //same as ApiVersion.Default
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc(options =>
        {
            options.Conventions.Add(new VersionByNamespaceConvention());
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        })
        .EnableApiVersionBinding();

        foreach (var apiVersion in ApiVersionConstants.AsList())
        {
            var documentName = $"v{apiVersion.MajorVersion}";

            services.Configure<ScalarOptions>(options => options.AddDocument(documentName));
            services.AddOpenApi(documentName, options =>
            {
                options.AddDocumentTransformer((document, context, _) =>
                {
                    var descriptionProvider = context.ApplicationServices
                        .GetRequiredService<IApiVersionDescriptionProvider>();
                    var versionDescription = descriptionProvider.ApiVersionDescriptions
                        .FirstOrDefault(x => x.GroupName == documentName);

                    document.Info.Version = versionDescription?.ApiVersion.ToString();

                    return Task.CompletedTask;
                });

                options.AddOperationTransformer((operation, context, _) =>
                {
                    operation.Deprecated = context.Description.IsDeprecated();

                    return Task.CompletedTask;
                });
            });
        }

        return services;
    }
}
