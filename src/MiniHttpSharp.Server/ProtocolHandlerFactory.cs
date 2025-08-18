using Microsoft.Extensions.Logging;
using MiniHttpSharp.Abstractions;
using MiniHttpSharp.Server.ProtocolHandlers.Http11;

namespace MiniHttpSharp.Server;

public class ProtocolHandlerFactory : IProtocolHandlerFactory
{
    public const int HTTP11 = 101;
    private readonly ILogger logger;

    public ProtocolHandlerFactory(ILogger logger)
    {
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));;
    }
    public IProtocolHandler Create(int protocolVersion)
    {

        if (protocolVersion == HTTP11)
        {
            return new Http11ProtocolHandler();
        }
        
        throw new ArgumentOutOfRangeException(nameof(protocolVersion), "Unknown protocol version");
    }
}