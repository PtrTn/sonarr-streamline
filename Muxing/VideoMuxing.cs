using Core;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddCoreServices();
services.AddScoped<VideoMuxing>();

using var provider = services.BuildServiceProvider();
var app = provider.GetRequiredService<VideoMuxing>();
return await app.Run(args);