// See https://aka.ms/new-console-template for more information

using Microsoft.Extensions.DependencyInjection;
using SonarrStreamline;
using SonarrStreamline.Platform;

var services = new ServiceCollection();

services.Scan(scan => scan
    .FromAssemblyOf<Program>()
    .AddClasses(c => c.Where(t => !typeof(IPlatformSpecific).IsAssignableFrom(t)))
    .AsSelfWithInterfaces()
    .WithScopedLifetime());

if (OperatingSystem.IsWindows())
{
    services.Scan(scan => scan
        .FromAssemblyOf<Program>()
        .AddClasses(c => c.AssignableTo<IWindowsPlatform>())
        .AsSelfWithInterfaces()
        .WithScopedLifetime());
}
if (OperatingSystem.IsLinux())
{
    services.Scan(scan => scan
        .FromAssemblyOf<Program>()
        .AddClasses(c => c.AssignableTo<ILinuxPlatform>())
        .AsSelfWithInterfaces()
        .WithScopedLifetime());
}
if (OperatingSystem.IsMacOS())
{
    services.Scan(scan => scan
        .FromAssemblyOf<Program>()
        .AddClasses(c => c.AssignableTo<IMacPlatform>())
        .AsSelfWithInterfaces()
        .WithScopedLifetime());
}

await using var provider = services.BuildServiceProvider();

var app = provider.GetRequiredService<App>();

return await app.Run();