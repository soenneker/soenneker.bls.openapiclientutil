using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Bls.HttpClients.Registrars;
using Soenneker.Bls.OpenApiClientUtil.Abstract;

namespace Soenneker.Bls.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class BlsOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="BlsOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddBlsOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddBlsOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IBlsOpenApiClientUtil, BlsOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="BlsOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddBlsOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddBlsOpenApiHttpClientAsSingleton()
                .TryAddScoped<IBlsOpenApiClientUtil, BlsOpenApiClientUtil>();

        return services;
    }
}
