using System.Net;
using Microsoft.Extensions.Logging;
using MiniHttpSharp.Abstractions;

namespace MiniHttpSharp.Server;

public class MiniHttpSharpBuilder : IServerBuilder
{
    private IPAddress address = IPAddress.Loopback;
    private int httpPort = 80;
    private readonly ILogger<MiniHttpSharpBuilder> logger;

    public MiniHttpSharpBuilder(ILogger<MiniHttpSharpBuilder> logger)
    {
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    public IServerBuilder UseHttpPort(int httpPort)
    {
        if (httpPort is < 0 or > 65535)
        {
            throw new ArgumentOutOfRangeException(nameof(httpPort));
        }
        
        this.httpPort = httpPort;

        return this;
    }

    public IServerBuilder UseStaticFiles()
    {
        throw new NotImplementedException();
    }

    public IServer Build()
    {
        var server = new MiniHttpSharp(
            new MiniHttpSharpConfiguration()
            {
                HttpEndPoint = new IPEndPoint(address, httpPort),
            },
            new ProtocolHandlerFactory(logger),
            logger);
        
        return server;
    }
}