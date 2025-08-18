namespace MiniHttpSharp.Abstractions;

public interface IProtocolHandlerFactory
{
    IProtocolHandler Create(int protocolVersion);
}