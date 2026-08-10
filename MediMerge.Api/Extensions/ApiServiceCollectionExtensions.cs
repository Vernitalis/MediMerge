namespace MediMerge.Api.Extensions;

using Microsoft.Extensions.DependencyInjection;
using MediMerge.Api.Middleware;
using MediMerge.Application;
using MediMerge.Infrastructure;

public static class ApiServiceCollectionExtensions
{
    public const string LocalDevCorsPolicy = "LocalDevCors";

    public static IServiceCollection AddApiLayer(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddOpenApi();
        services.AddApplication();
        services.AddInfrastructure();
        services.AddCors(options =>
        {
            options.AddPolicy(LocalDevCorsPolicy, policy =>
            {
                policy
                    .SetIsOriginAllowed(origin =>
                    {
                        if (!Uri.TryCreate(origin, UriKind.Absolute, out Uri? parsedOrigin))
                        {
                            return false;
                        }

                        bool isLocalhost =
                            parsedOrigin.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
                            parsedOrigin.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase);

                        bool isHttpScheme =
                            parsedOrigin.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
                            parsedOrigin.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

                        return isLocalhost && isHttpScheme;
                    })
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
}
