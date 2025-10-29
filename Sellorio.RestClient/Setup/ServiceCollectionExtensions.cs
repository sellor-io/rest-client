using System;
using System.Linq;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Sellorio.RestClient.Setup;

public static class ServiceCollectionExtensions
{
    public static IHttpClientBuilder? AddRestClient<TInterface, TImplementation>(this IServiceCollection services)
        where TImplementation : TInterface
        where TInterface : class
    {
        return services.AddRestClient<TInterface, TImplementation>((Action<HttpClient>?)null);
    }

    public static IHttpClientBuilder? AddRestClient<TInterface, TImplementation>(this IServiceCollection services, Action<HttpClient>? configureClient)
        where TImplementation : TInterface
        where TInterface : class
    {
        if (services.Any(x => x.ServiceType == typeof(TInterface)))
        {
            return null;
        }

        var httpClientName = ">>" + typeof(TImplementation).Name;

        var httpClientBuilder =
            configureClient == null
                ? services.AddHttpClient(httpClientName)
                : services.AddHttpClient(httpClientName, configureClient);

        services.AddRestClient<TInterface, TImplementation>(httpClientName);

        return httpClientBuilder;
    }

    public static IServiceCollection AddRestClient<TInterface, TImplementation>(this IServiceCollection services, string httpClientName)
        where TImplementation : TInterface
        where TInterface : class
    {
        if (services.Any(x => x.ServiceType == typeof(TInterface)))
        {
            return services;
        }

        var constructors = typeof(TImplementation).GetConstructors();

        if (constructors.Length != 1)
        {
            throw new InvalidOperationException("Only a single constructor is supported.");
        }

        var constructor = constructors[0];

        services.AddTransient<TInterface>(svc =>
        {
            var httpClientFactory = svc.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(httpClientName);
            var authorizationProvider = svc.GetRequiredService<IAuthorizationProvider>();
            var restClient = new RestClient(httpClient, authorizationProvider);

            var constructorParameters =
                constructor.GetParameters()
                    .Select(x => x.ParameterType == typeof(IRestClient) ? restClient : svc.GetRequiredService(x.ParameterType))
                    .ToArray();

            return (TImplementation)constructor.Invoke(constructorParameters);
        });

        return services;
    }
}
