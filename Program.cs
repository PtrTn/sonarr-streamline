// See https://aka.ms/new-console-template for more information

using Microsoft.Extensions.DependencyInjection;
using SonarrStreamline;

var services = new ServiceCollection();

services.Scan(scan => scan
    .FromAssemblyOf<Program>()
    .AddClasses()
    .AsSelfWithInterfaces()
    .WithScopedLifetime());

await using var provider = services.BuildServiceProvider();

var app = provider.GetRequiredService<App>();

return await app.Run();