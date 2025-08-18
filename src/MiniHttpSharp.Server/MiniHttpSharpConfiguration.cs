using System.Net;

namespace MiniHttpSharp.Server;

public class MiniHttpSharpConfiguration
{
        public const int DefaultThreadPoolSize = 4;
    
        public IPEndPoint HttpEndPoint { get; init; } = new(IPAddress.Loopback, 80);
        public int ThreadPoolSize { get; init; } = DefaultThreadPoolSize;
}