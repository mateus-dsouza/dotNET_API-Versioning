using CodeLab.APIVersioned.API.Infrastructure.APIVersioning;
using Scalar.AspNetCore;

namespace CodeLab.APIVersioned.API.Endpoints;

public static class EndpointBuilder
{
    extension(WebApplication app)
    {
        public WebApplication EndpointsBuild()
        {
            var api = app
                .NewVersionedApi()
                .MapGroup("/api/v{version:apiVersion}");

            var v1 = api
                .MapGroup("/forecasts")
                .HasApiVersion(APIVersions.V1)
                .WithTags("Weather Forecast")
                .Deprecated();
            var v2 = api
                .MapGroup("/forecasts")
                .HasApiVersion(APIVersions.V2)
                .WithTags("Weather Forecast");
            var v3 = api
                .MapGroup("/forecasts")
                .HasApiVersion(APIVersions.V3)
                .WithTags("Weather Forecast");

            V1.Endpoint.Map(v1);
            V2.Endpoint.Map(v2);
            V3.Endpoint.Map(v3);

            return app;
        }
    }
}
