using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MiniHttpSharp.Abstractions;
using MiniHttpSharp.Server;

var serviceCollection = new ServiceCollection();
ConfigureServices(serviceCollection);

var serviceProvider = serviceCollection.BuildServiceProvider();

var serverBuilder = serviceProvider.GetService<IServerBuilder>();

if (serverBuilder == null)
{
    serviceProvider.GetService<ILogger>()?.LogError("Error creating ServerBuilder");
    return;
}

var server = serverBuilder
    .UseHttpPort(8080)
    .Build();

server.Start();

Console.WriteLine("Press Enter to stop...");
Console.ReadLine();

server.Stop();

void ConfigureServices(IServiceCollection services)
{
    services.AddLogging(configure => configure.AddConsole());

    services.AddTransient<IServerBuilder>(services => new MiniHttpSharpBuilder(
            services.GetService<ILogger<MiniHttpSharpBuilder>>()
        )
    );
}