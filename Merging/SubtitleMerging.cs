using Core;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddCoreServices();
services.AddScoped<SubtitleMerging>();

using var provider = services.BuildServiceProvider();
var app = provider.GetRequiredService<SubtitleMerging>();
return await app.Run(args);