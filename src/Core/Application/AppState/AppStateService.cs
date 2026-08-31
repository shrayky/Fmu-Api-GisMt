using Domain.AppState.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Shared.Attributes;

namespace Application.AppState;

[AutoRegisterService(ServiceLifetime.Singleton)]
public class AppStateService : IApplicationState
{
    private bool DbStateCurrent { get; set; } = false;
    private bool ApplicationNeedRessart { get; set; } = false;
    public bool DbState() => DbStateCurrent;

    public void DbStateUpdate(bool isOnLine) => DbStateCurrent = isOnLine;

    public bool NeedRestart() => ApplicationNeedRessart;

    public void UpdateNeedRestart(bool need) => ApplicationNeedRessart = need;
}
