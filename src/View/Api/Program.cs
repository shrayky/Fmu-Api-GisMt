
using Api.Workers;
using Application;
using CentralCallback;
using Configuration;
using Domain.Configuration;
using Logger;
using Shared.Installer;
using TrueApi;

var settingsLoadResult = await ParametersLoader.LoadFromAppFolder();
Parameters appSettings = new();

if (settingsLoadResult.IsSuccess)
    appSettings = settingsLoadResult.Value;

if (args.Contains("--help"))
{
    Console.WriteLine("Использование:");
    Console.WriteLine("--service - запуск в режиме службы (рабочий режим под host)");
    Console.WriteLine("--install - установка службы (через fmu-api-central.exe)");
    Console.WriteLine("--uninstall - удаление службы");
    return;
}

if (HostProcessLauncher.IsHostCommand(args))
    Environment.Exit(HostProcessLauncher.Run(args));

if (args.Length > 0 && !args.Contains("--service"))
    return;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls($"http://+:{appSettings.ServerSettings.ApiIpPort}");

builder.Services.AddMemoryCache();

builder.Services.AddConfigurationServices();
builder.Services.AddConfigureLogger(appSettings.LoggerSettings);
builder.Services.AddApplicationServices();
builder.Services.AddTrueApiServices();
builder.Services.AddCentralCallbackServices();

builder.Services.AddControllers();

builder.Services.AddHostedService<AfterStartWorker>();
builder.Services.AddHostedService<GisMtOperationWorker>();

var app = builder.Build();

app.UseAuthorization();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
