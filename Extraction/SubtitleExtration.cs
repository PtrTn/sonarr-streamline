using Core;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddCoreServices();
services.AddScoped<SubtitleExtraction>();

using var provider = services.BuildServiceProvider();
var app = provider.GetRequiredService<SubtitleExtraction>();
return await app.Run();