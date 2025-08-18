using System.Collections.Concurrent;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using MiniHttpSharp.Abstractions;

namespace MiniHttpSharp.Server;

public class MiniHttpSharp : IServer
{
    private readonly ILogger logger;
    private readonly IProtocolHandlerFactory protocolHandlerFactory;
    private bool running;
    private int nextClientId = 1;
    //Thread-safe, lock-free,...
    private readonly ConcurrentQueue<MiniWebClientConnection> waitingClients = new();
    //??
    private static EventWaitHandle clientConnectionWaitHandle = new(false, EventResetMode.AutoReset);
    
    private CancellationTokenSource acceptCancellationTokenSource = new();
    private CancellationToken acceptCancellationToken;
    private MiniHttpSharpConfiguration config;
    private TcpListener? server;

    public MiniHttpSharp(
        MiniHttpSharpConfiguration config, 
        IProtocolHandlerFactory protocolHandlerFactory,
        ILogger logger)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.protocolHandlerFactory = protocolHandlerFactory ?? throw new ArgumentNullException(nameof(protocolHandlerFactory));;
        this.logger = logger;
    }
    
    public void Start()
    {
        logger.LogInformation(" Starting MiniHttpSharp");
        
        running = true;
        
        acceptCancellationToken = acceptCancellationTokenSource.Token;
        
        new Thread(ClientConnectionListeningProc){IsBackground = false}.Start();
        
        // for (int i = 1; i <= config.ThreadPoolSize; i++)
        // {
        //     var thread = new Thread(ClientConnectionProcessingProc) { IsBackground = false };
        //     thread.Start(i);
        // }
        
    }

    public void Stop()
    {
        running = false;
        acceptCancellationTokenSource.Cancel();
        server?.Stop();

        Task.Delay(5000).Wait();
    }

    private async void ClientConnectionListeningProc()
    {
        //TcpListener ??
        server = new(config.HttpEndPoint);
        server.Start();
        
        logger.LogInformation("Server has started on {binding}.", config.HttpEndPoint);

        while (running)
        {
            try
            {
                TcpClient  client = await server.AcceptTcpClientAsync(acceptCancellationToken);
                
                HandleNewClientConnection(client);
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                logger.LogError(ex, null);
            }
        }
        
    }

    private void HandleNewClientConnection(TcpClient tcpClient)
    {
        var client = new MiniWebClientConnection(
            nextClientId++,
            tcpClient,
            protocolHandlerFactory.Create(ProtocolHandlerFactory.HTTP11), // A connection always starts with HTTP 1.1 
            MiniWebClientConnection.States.Pending
        );

        waitingClients.Enqueue(client);
        logger.LogInformation("New client connected from {endpoint}, threadId {threadId}", 
            tcpClient.Client.RemoteEndPoint, Thread.CurrentThread.ManagedThreadId);

        clientConnectionWaitHandle.Set();
    }

    private void ClientConnectionProcessingProc(object? data)
    {
        
    }
}