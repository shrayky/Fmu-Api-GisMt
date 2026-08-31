using Microsoft.Extensions.DependencyInjection;
using Shared.Attributes;
using System.Net.Http.Headers;
using System.Reflection;
using TrueApi.Services;

namespace TrueApi;

public static class TrueApiRegistrationExtension
{
    /// <summary>
    /// Регистрирует HTTP-клиенты TrueAPI ГИС МТ.
    /// </summary>
    public static IServiceCollection AddTrueApiServices(this IServiceCollection services)
    {
        services.AddAutoRegisteredServices([Assembly.GetExecutingAssembly()]);

        services.AddHttpClient(GisMtTrueApiHttp.HttpClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        });

        return services;
    }
}
