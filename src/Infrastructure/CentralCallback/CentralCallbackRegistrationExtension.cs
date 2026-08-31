using Microsoft.Extensions.DependencyInjection;
using Shared.Attributes;
using System.Net.Http.Headers;
using System.Reflection;

namespace CentralCallback;

public static class CentralCallbackRegistrationExtension
{
    public const string HttpClientName = "CentralCallback";

    /// <summary>
    /// Регистрирует HTTP-клиент callback в fmu-api-central.
    /// </summary>
    public static IServiceCollection AddCentralCallbackServices(this IServiceCollection services)
    {
        services.AddAutoRegisteredServices([Assembly.GetExecutingAssembly()]);

        services.AddHttpClient(HttpClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services;
    }
}
