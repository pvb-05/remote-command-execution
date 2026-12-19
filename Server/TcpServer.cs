using System.Net;
using System.Net.Sockets;

namespace Server
{
    // Lớp quản lý kết nối TCP, duyệt kết nối và tạo luồng riêng cho từng Client
    public class TcpServer
    {
        private readonly string ip;
        private readonly int port;
        private readonly TcpListener listener;
        private readonly Authentication auth;
        private readonly Action<string> log;
        private readonly Action<string>? onStartFailed;
        private readonly Action<List<string>, List<string>>? onClientsChanged;
        private volatile bool isRunning = false;

        private readonly object clientsLock = new object();
        private readonly List<ClientSession> pendingClients = new List<ClientSession>();
        private readonly List<ClientSession> connectedClients = new List<ClientSession>();

        // Khởi tạo TCP Server sử dụng chung đối tượng Authentication từ giao diện
        public TcpServer(
            string ip,
            int port,
            Authentication auth,
            Action<string> log,
            Action<string>? onStartFailed = null,
            Action<List<string>, List<string>>? onClientsChanged = null)
        {
            this.ip = ip;
            this.port = port;
            this.listener = new TcpListener(IPAddress.Parse(ip), port);
            this.auth = auth;
            this.log = log;
            this.onStartFailed = onStartFailed;
            this.onClientsChanged = onClientsChanged;
        }

        // Khởi tạo TCP Server đọc danh sách tài khoản trực tiếp từ users.json
        public TcpServer(
            string ip,
            int port,
            Action<string> log,
            Action<string>? onStartFailed = null,
            Action<List<string>, List<string>>? onClientsChanged = null)
            : this(ip, port, new Authentication(), log, onStartFailed, onClientsChanged)
        {
        }

        // Khởi tạo TCP Server với cấu hình mạng, tài khoản và các callback giao diện
        public TcpServer(
            string ip,
            int port,
            string username,
            string password,
            Action<string> log,
            Action<string>? onStartFailed = null,
            Action<List<string>, List<string>>? onClientsChanged = null)
            : this(ip, port, new Authentication(username, password), log, onStartFailed, onClientsChanged)
        {
        }

        // Bắt đầu lắng nghe kết nối TCP và cấp phát Thread xử lý từng Client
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
                    ClientSession session = new ClientSession(client);

                    lock (clientsLock)
                    {
                        pendingClients.Add(session);
                    }
                    NotifyClientsChanged();

                    Thread thread = new Thread(() => HandleClientSession(session))
                    {
                        IsBackground = true
                    };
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

        // Chấp nhận một Client đang nằm trong danh sách Chờ duyệt
        public void ApproveClient(string endpoint)
        {
            ResolvePendingClient(endpoint, true);
        }

        // Từ chối một Client đang nằm trong danh sách Chờ duyệt
        public void RejectClient(string endpoint)
        {
            ResolvePendingClient(endpoint, false);
        }

        // Ngắt kết nối một Client đang ở trạng thái Đang kết nối
        public void DisconnectClient(string endpoint)
        {
            lock (clientsLock)
            {
                foreach (ClientSession session in connectedClients)
                {
                    if (session.EndPoint == endpoint)
                    {
                        session.Client.Close();
                        break;
                    }
                }
            }
        }

        // Ngắt kết nối toàn bộ phiên đang online của một tài khoản khi bị khóa hoặc xóa
        public void DisconnectUser(string username)
        {
            lock (clientsLock)
            {
                foreach (ClientSession session in connectedClients)
                {
                    if (session.IsAuthenticated &&
                        session.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                    {
                        log($"Ngắt kết nối phiên đang online của tài khoản '{session.Username}' ({session.EndPoint})");
                        session.Client.Close();
                    }
                }
            }
        }

        // Dừng Server, giải phóng toàn bộ Client đang chờ/kết nối và xóa bộ đếm khóa tạm
        public void Stop()
        {
            isRunning = false;
            listener.Stop();

            lock (clientsLock)
            {
                foreach (ClientSession session in pendingClients)
                {
                    session.IsApproved = false;
                    SignalWaitEvent(session);
                    session.Client.Close();
                }
                pendingClients.Clear();

                foreach (ClientSession session in connectedClients)
                {
                    session.Client.Close();
                }
                connectedClients.Clear();
            }

            auth.ClearRateLimits();
            NotifyClientsChanged();
            log("Server đã dừng hoạt động");
        }

        // Chạy vòng xử lý một Client và dọn khỏi danh sách khi kết thúc phiên
        private void HandleClientSession(ClientSession session)
        {
            ClientHandler.Handle(session, log, auth, NotifyClientsChanged);

            lock (clientsLock)
            {
                pendingClients.Remove(session);
                connectedClients.Remove(session);
            }
            NotifyClientsChanged();
        }

        // Xử lý chung cho thao tác Chấp nhận hoặc Từ chối Client đang chờ duyệt
        private void ResolvePendingClient(string endpoint, bool approved)
        {
            lock (clientsLock)
            {
                ClientSession? target = null;
                foreach (ClientSession session in pendingClients)
                {
                    if (session.EndPoint == endpoint)
                    {
                        target = session;
                        break;
                    }
                }

                if (target != null)
                {
                    pendingClients.Remove(target);
                    if (approved)
                    {
                        connectedClients.Add(target);
                    }
                    target.IsApproved = approved;
                    SignalWaitEvent(target);
                }
            }
            NotifyClientsChanged();
        }

        // Đánh thức luồng đang chờ duyệt một cách an toàn
        private static void SignalWaitEvent(ClientSession session)
        {
            try
            {
                session.WaitEvent.Set();
            }
            catch (ObjectDisposedException)
            {
            }
        }

        // Gửi 2 danh sách Chờ duyệt và Đang kết nối về giao diện Server
        private void NotifyClientsChanged()
        {
            if (onClientsChanged == null) return;

            List<string> pending = new List<string>();
            List<string> connected = new List<string>();

            lock (clientsLock)
            {
                foreach (ClientSession c in pendingClients)
                {
                    pending.Add(c.EndPoint);
                }
                foreach (ClientSession c in connectedClients)
                {
                    connected.Add(c.DisplayText);
                }
            }

            onClientsChanged(pending, connected);
        }
    }
}
