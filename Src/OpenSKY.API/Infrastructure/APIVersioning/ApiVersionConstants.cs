using System.Reflection;
using Asp.Versioning;

namespace OpenSKY.API.Infrastructure.APIVersioning;

public static class ApiVersionConstants
{
    public readonly static ApiVersion V1 = new(1, 0);
    public readonly static ApiVersion V2 = new(2, 0);
    public readonly static ApiVersion V3 = new(3, 0);

    public static IEnumerable<ApiVersion> AsList()
        => typeof(ApiVersionConstants)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(fi => fi.GetValue(null))
            .Cast<ApiVersion>();
}