using System.Net.Sockets;
using MiniHttpSharp.Abstractions;

namespace MiniHttpSharp.Server;

public class MiniWebClientConnection
{
    public enum States
    {
        Pending,
        BuildingRequestObject,
        RequestObjectReady,
        CallingResource,
        CallingResourceReady,
        ResponseObjectReady,
        ReadyToClose
    }
    
    public MiniWebClientConnection(int id, TcpClient  tcpClient, IProtocolHandler  connectionHandler, States initState)
    {
        Id = id;
        TcpClient = tcpClient;
        this.State = initState;
        ProtocolHandler = connectionHandler;
    }
    
    public int Id { get; }
    public TcpClient TcpClient { get; }
    public IProtocolHandler ProtocolHandler { get; }
    public States State { get; set; }
}