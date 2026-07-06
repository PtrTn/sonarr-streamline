using Core.Platform;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblies(typeof(ServiceCollectionExtensions).Assembly)
            .AddClasses(c => c.Where(t => !typeof(IPlatformSpecific).IsAssignableFrom(t)))
            .AsSelfWithInterfaces()
            .WithScopedLifetime());

        if (OperatingSystem.IsWindows())
        {
            services.Scan(scan => scan
                .FromAssemblies(typeof(ServiceCollectionExtensions).Assembly)
                .AddClasses(c => c.AssignableTo<IWindowsPlatform>())
                .AsSelfWithInterfaces()
                .WithScopedLifetime());
        }
        if (OperatingSystem.IsLinux())
        {
            services.Scan(scan => scan
                .FromAssemblies(typeof(ServiceCollectionExtensions).Assembly)
                .AddClasses(c => c.AssignableTo<ILinuxPlatform>())
                .AsSelfWithInterfaces()
                .WithScopedLifetime());
        }
        if (OperatingSystem.IsMacOS())
        {
            services.Scan(scan => scan
                .FromAssemblies(typeof(ServiceCollectionExtensions).Assembly)
                .AddClasses(c => c.AssignableTo<IMacPlatform>())
                .AsSelfWithInterfaces()
                .WithScopedLifetime());
        }

        return services;
    }

}