namespace MiniHttpSharp.Abstractions;

public interface IServerBuilder
{
        IServerBuilder UseHttpPort(int httpPort);
        IServerBuilder UseStaticFiles();
        IServer Build();
    
}