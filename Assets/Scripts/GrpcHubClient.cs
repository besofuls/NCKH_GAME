using UnityEngine;
using ControlHub.Proto;
using Grpc.Net.Client;
using Grpc.Core;
using Cysharp.Net.Http;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

public class GrpcHubClient : MonoBehaviour
{
    private HubService.HubServiceClient client;
    private AsyncDuplexStreamingCall<HubMessage, HubMessage> stream;
    private GrpcChannel channel;
    private readonly ConcurrentQueue<HubMessage> sendQueue = new();

    public static event Action<string> OnAICommand;

    public static GrpcHubClient Instance { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    async void Start()
    {
        // Debug.Log("🔌 Kết nối tới Hub (HTTP/2 real-time)...");

        // // Cho phép HTTP/2 không mã hóa (h2c)
        // AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        // // Sử dụng YetAnotherHttpHandler để hỗ trợ HTTP/2 trong Unity
        // var handler = new YetAnotherHttpHandler();

        // handler.Http2Only = true; // Ép chỉ dùng HTTP/2 để tránh handshake chậm

        // // Kết nối Hub (port 5081, h2c)
        // channel = GrpcChannel.ForAddress("https://8cc91fdf8cff.ngrok-free.app", new GrpcChannelOptions
        // {
        //     HttpHandler = handler
        // });

        // client = new HubService.HubServiceClient(channel);

        // try
        // {
        //     stream = client.Connect();

        //     // 1. Gửi Identify UNITY
        //     await stream.RequestStream.WriteAsync(new HubMessage
        //     {
        //         Identify = new Identify { Role = "UNITY" }
        //     });

        //     Debug.Log("✅ UNITY đã gửi Identify (HTTP/2)");

        //     // 2. Chạy luồng gửi/nhận
        //     _ = ProcessSendQueue();
        //     _ = ListenCommand();
        // }
        // catch (Exception ex)
        // {
        //     Debug.LogError("❌ Lỗi kết nối: " + ex);
        // }
        Debug.Log("🔌 Kết nối tới Hub (HTTPS HTTP/2 real-time qua ngrok)...");

        // DÙNG HTTPS → KHÔNG cần h2c unencrypted:
        // AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        var handler = new YetAnotherHttpHandler
        {
            Http2Only = true
            // KHÔNG dùng DangerousAcceptAnyServerCertificateValidator
        };

        channel = GrpcChannel.ForAddress("https://e3b6c609ac37.ngrok-free.app", new GrpcChannelOptions
        {
            HttpHandler = handler
        });

        client = new HubService.HubServiceClient(channel);

        try
        {
            stream = client.Connect();

            // 1. Gửi Identify UNITY
            await stream.RequestStream.WriteAsync(new HubMessage
            {
                Identify = new Identify { Role = "UNITY" }
            });

            Debug.Log("✅ UNITY đã gửi Identify (HTTPS HTTP/2)");

            // 2. Chạy luồng gửi/nhận
            _ = ProcessSendQueue();
            _ = ListenCommand();
        }
        catch (Exception ex)
        {
            Debug.LogError("❌ Lỗi kết nối: " + ex);
        }
    }

    void OnEnable() => Application.logMessageReceived += HandleUnityLog;
    void OnDisable() => Application.logMessageReceived -= HandleUnityLog;

    void HandleUnityLog(string msg, string stack, LogType type)
    {
        if (msg.Contains("Grpc")) return; // tránh lặp

        sendQueue.Enqueue(new HubMessage
        {
            Log = new LogEntry
            {
                Source = "UNITY",
                Level = type.ToString(),
                Message = msg,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            }
        });
    }

    async Task ProcessSendQueue()
    {
        while (this != null)
        {
            if (stream != null && sendQueue.TryDequeue(out var msg))
            {
                try
                {
                    await stream.RequestStream.WriteAsync(msg);
                    // Với YetAnotherHttpHandler, thêm lệnh Yield để giải phóng luồng gửi
                    await Task.Yield();
                }
                catch (Exception e) { Debug.LogWarning(e); }
            }
            else { await Task.Delay(1); } // Giảm delay xuống 1ms cho real-time
        }
    }

    // async Task ListenCommand()
    // {
    //     try
    //     {
    //         while (stream != null &&
    //                await stream.ResponseStream.MoveNext(System.Threading.CancellationToken.None))
    //         {
    //             var msg = stream.ResponseStream.Current;

    //             if (msg.PayloadCase == HubMessage.PayloadOneofCase.Command)
    //             {
    //                 string cmd = msg.Command.Name;

    //                 if (cmd == "TEST_PONG")
    //                     Debug.Log("✅✅✅ KẾT NỐI 2 CHIỀU THÀNH CÔNG! (Ping -> Pong)");
    //                 else
    //                     Debug.Log("🎮 Command from AI: " + cmd);
    //             }
    //         }
    //     }
    //     catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
    //     {
    //         // Stream bị hủy do Stop Play / Destroy -> bình thường
    //     }
    //     catch (Exception e)
    //     {
    //         Debug.LogWarning(e);
    //     }
    // }
    async Task ListenCommand()
    {
        try
        {
            await foreach (var msg in stream.ResponseStream.ReadAllAsync())
            {
                if (msg.PayloadCase == HubMessage.PayloadOneofCase.Command)
                {
                    Debug.Log("🎮 AI Command: " + msg.Command.Name);
                    OnAICommand?.Invoke(msg.Command.Name);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Disconnected: " + e.Message);
        }
    }
    private async void OnDestroy()
    {
        try
        {
            if (stream != null)
                await stream.RequestStream.CompleteAsync();
        }
        catch { }

        channel?.Dispose();
    }

    void Update()
    {
        // TEST: ngoài Debug.Log, đẩy thẳng 1 log lên Hub
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("TEST_PING");

            sendQueue.Enqueue(new HubMessage
            {
                Log = new LogEntry
                {
                    Source = "UNITY",
                    Level = "INFO",
                    Message = "Manual TEST log from Space key",
                    Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                }
            });
        }
    }

    // hàm giúp gửi đúng msg (tránh có những log rác liên quan đến lỗi unity)
    public void SendSensorLog(string json)
    {
        if (stream == null) return;

        sendQueue.Enqueue(new HubMessage
        {
            Log = new LogEntry
            {
                Source = "UNITY",
                Level = "SENSOR",
                Message = json,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            }
        });
    }
}
