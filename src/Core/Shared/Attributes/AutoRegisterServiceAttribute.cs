using Microsoft.Extensions.DependencyInjection;

namespace Shared.Attributes;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class AutoRegisterServiceAttribute : Attribute
{
    public ServiceLifetime Lifetime { get; }

    public AutoRegisterServiceAttribute(ServiceLifetime lifetime = ServiceLifetime.Scoped)
    {
        Lifetime = lifetime;
    }
}