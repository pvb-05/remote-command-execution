using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Server
{
    public class TcpServer
    {
        private readonly string ip;
        private readonly int port;
        private readonly TcpListener listener;
        private readonly Authentication auth;
        private readonly Action<string> log;
        private readonly Action<string>? onStartFailed;
        private readonly Action<List<string>>? onClientsChanged;
        private volatile bool isRunning = false;

        private readonly List<TcpClient> clients = new List<TcpClient>();

        public TcpServer(
            string ip,
            int port,
            string username,
            string password,
            Action<string> log,
            Action<string>? onStartFailed = null,
            Action<List<string>>? onClientsChanged = null)
        {
            this.ip = ip;
            this.port = port;
            this.listener = new TcpListener(IPAddress.Parse(ip), port);
            this.auth = new Authentication(username, password);
            this.log = log;
            this.onStartFailed = onStartFailed;
            this.onClientsChanged = onClientsChanged;
        }

        private void NotifyClientsChanged()
        {
            if (onClientsChanged == null) return;

            List<string> endpoints;
            lock (clients)
            {
                endpoints = new List<string>();
                foreach (var c in clients)
                {
                    endpoints.Add(c.Client.RemoteEndPoint?.ToString() ?? "Unknown");
                }
            }
            onClientsChanged(endpoints);
        }

        public void Start()
        {
            try
            {
                listener.Start();
                isRunning = true;
                log($"Server đang chạy tại {ip}:{port}");
            }
            catch (Exception ex)
            {
                isRunning = false;
                log("Không thể khởi động Server: " + ex.Message);
                onStartFailed?.Invoke(ex.Message);
                return;
            }

            try
            {
                while (isRunning)
                {
                    TcpClient client = listener.AcceptTcpClient();

                    lock (clients) { clients.Add(client); }
                    NotifyClientsChanged();

                    Thread thread = new Thread(() =>
                    {
                        ClientHandler.Handle(client, log, auth);

                        lock (clients) { clients.Remove(client); }
                        NotifyClientsChanged();
                    });

                    thread.IsBackground = true;
                    thread.Start();
                }
            }
            catch (SocketException)
            {
                // Khi Stop() đóng listener, AcceptTcpClient sẽ kết thúc
            }
            finally
            {
                isRunning = false;
                listener.Stop();
            }
        }

        public void Stop()
        {
            isRunning = false;
            listener.Stop();

            lock (clients)
            {
                foreach (TcpClient client in clients)
                {
                    client.Close();
                }
                clients.Clear();
            }

            NotifyClientsChanged();
            log("Server đã dừng hoạt động");
        }
    }
}