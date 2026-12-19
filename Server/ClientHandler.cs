using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Message = Shared.Message;

namespace Server
{
    // Thông tin một phiên kết nối Client dùng để quản lý duyệt, tài khoản và phân quyền
    public class ClientSession
    {
        public TcpClient Client { get; }
        public string EndPoint { get; }
        public string IpAddress { get; }
        public bool IsApproved { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
        public ManualResetEventSlim WaitEvent { get; } = new ManualResetEventSlim(false);

        public string DisplayText => IsAuthenticated
            ? $"{EndPoint} - {Username} ({Role})"
            : $"{EndPoint} - Chưa đăng nhập";

        public ClientSession(TcpClient client)
        {
            Client = client;
            EndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

            if (client.Client.RemoteEndPoint is IPEndPoint ipEp)
            {
                IPAddress addr = ipEp.Address.IsIPv4MappedToIPv6 ? ipEp.Address.MapToIPv4() : ipEp.Address;
                IpAddress = addr.ToString();
            }
            else
            {
                IpAddress = EndPoint;
            }
        }
    }

    // Lớp xử lý chờ duyệt, giao tiếp JSON, xác thực, phân quyền và thực thi lệnh
    public class ClientHandler
    {
        // Vòng lặp chính tiếp nhận và phản hồi thông điệp của một Client
        public static void Handle(
            ClientSession session,
            Action<string> log,
            Authentication auth,
            Action? onSessionChanged = null)
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            TcpClient client = session.Client;
            log($"Thread {threadId}: Client {session.EndPoint} đang chờ duyệt.");

            try
            {
                NetworkStream stream = client.GetStream();
                stream.ReadTimeout = 300000;

                StreamReader reader = new StreamReader(stream);
                StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

                if (!WaitForApproval(session, writer, threadId, log))
                {
                    return;
                }

                // Vòng lặp đọc và xử lý từng thông điệp JSON từ Client
                while (true)
                {
                    string? data = reader.ReadLine();
                    if (data == null)
                    {
                        break;
                    }

                    bool shouldDisconnect = false;
                    Message response = ProcessRequest(data, session, threadId, log, auth, onSessionChanged, out shouldDisconnect);

                    writer.WriteLine(JsonSerializer.Serialize(response));

                    if (shouldDisconnect)
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                log($"Lỗi Thread {threadId}: {ex.Message}");
            }
            finally
            {
                // Giải phóng WaitEvent và đóng kết nối của Client
                session.WaitEvent.Dispose();
                client.Close();
                log($"Client {session.EndPoint} (Thread {threadId}) đã ngắt kết nối");
            }
        }

        // Chờ tối đa 60 giây để Admin duyệt và gửi gói phản hồi tương ứng cho Client
        private static bool WaitForApproval(
            ClientSession session,
            StreamWriter writer,
            int threadId,
            Action<string> log)
        {
            bool signaled = false;
            for (int i = 0; i < 300; i++) // 300 * 200ms = 60s
            {
                if (session.Client.Client.Poll(0, SelectMode.SelectRead) && session.Client.Client.Available == 0)
                    return false;

                if (signaled = session.WaitEvent.Wait(200))
                    break;
            }

            if (!signaled || !session.IsApproved)
            {
                Message rejectMsg = new Message
                {
                    Type = "CONNECT_REJECTED",
                    Success = false,
                    Output = signaled ? "Server đã từ chối kết nối!" : "Hết thời gian chờ duyệt kết nối (60s)!"
                };
                writer.WriteLine(JsonSerializer.Serialize(rejectMsg));
                log($"Thread {threadId}: Từ chối/hết giờ chờ duyệt Client {session.EndPoint}");
                return false;
            }

            Message acceptMsg = new Message
            {
                Type = "CONNECT_ACCEPTED",
                Success = true,
                Output = "Server đã chấp nhận kết nối!"
            };
            writer.WriteLine(JsonSerializer.Serialize(acceptMsg));
            log($"Thread {threadId}: Đã chấp nhận Client {session.EndPoint}");
            return true;
        }

        // Giải mã JSON và điều phối đến hàm xử lý tương ứng theo Type
        private static Message ProcessRequest(
            string data,
            ClientSession session,
            int threadId,
            Action<string> log,
            Authentication auth,
            Action? onSessionChanged,
            out bool shouldDisconnect)
        {
            shouldDisconnect = false;

            try
            {
                Message? request = JsonSerializer.Deserialize<Message>(data);
                if (request == null)
                {
                    log($"Client {session.EndPoint} (Thread {threadId}) gửi yêu cầu rỗng");
                    return CreateResult(false, "Yêu cầu không hợp lệ");
                }

                switch (request.Type)
                {
                    case "REGISTER":
                        return HandleRegister(request, session, threadId, log, auth);

                    case "LOGIN":
                        return HandleLogin(request, session, threadId, log, auth, onSessionChanged, out shouldDisconnect);

                    case "COMMAND":
                        return HandleCommand(request, session, threadId, log);

                    default:
                        log($"Client {session.EndPoint} (Thread {threadId}) gửi loại yêu cầu không hợp lệ: {request.Type}");
                        return CreateResult(false, "Loại yêu cầu không hợp lệ");
                }
            }
            catch (JsonException)
            {
                log($"Client {session.EndPoint} (Thread {threadId}) gửi dữ liệu JSON không hợp lệ");
                return CreateResult(false, "JSON không hợp lệ");
            }
        }

        // Xử lý yêu cầu đăng ký tài khoản mới quyền User (không ghi mật khẩu ra log)
        private static Message HandleRegister(
            Message request,
            ClientSession session,
            int threadId,
            Action<string> log,
            Authentication auth)
        {
            log($"Client {session.EndPoint} (Thread {threadId}) gửi REGISTER (Username: {request.Username})");

            if (session.IsAuthenticated)
            {
                return new Message
                {
                    Type = "REGISTER_RESULT",
                    Success = false,
                    Output = "Phiên hiện tại đã đăng nhập, không thể đăng ký mới!"
                };
            }

            bool regResult = auth.Register(session.IpAddress, request.Username, request.Password, out string regMessage);
            log($"Thread {threadId}: {session.EndPoint} đăng ký '{request.Username}' -> {(regResult ? "Thành công" : regMessage)}");

            return new Message
            {
                Type = "REGISTER_RESULT",
                Success = regResult,
                Output = regMessage
            };
        }

        // Xử lý yêu cầu đăng nhập và khóa tạm 30s khi sai quá 3 lần (không ghi mật khẩu ra log)
        private static Message HandleLogin(
            Message request,
            ClientSession session,
            int threadId,
            Action<string> log,
            Authentication auth,
            Action? onSessionChanged,
            out bool shouldDisconnect)
        {
            shouldDisconnect = false;
            log($"Client {session.EndPoint} (Thread {threadId}) gửi LOGIN (Username: {request.Username})");

            if (session.IsAuthenticated)
            {
                return new Message
                {
                    Type = "LOGIN_RESULT",
                    Success = false,
                    Output = "Phiên hiện tại đã đăng nhập!"
                };
            }

            UserAccount? account = auth.Login(
                session.IpAddress,
                request.Username,
                request.Password,
                out string loginMessage,
                out shouldDisconnect);

            if (account != null)
            {
                session.IsAuthenticated = true;
                session.Username = account.Username;
                session.Role = account.Role;

                log($"Thread {threadId}: {session.EndPoint} đăng nhập thành công ({account.Username} - {account.Role})");
                onSessionChanged?.Invoke();
            }
            else
            {
                log($"Thread {threadId}: {session.EndPoint} đăng nhập thất bại -> {loginMessage}");
            }

            return new Message
            {
                Type = "LOGIN_RESULT",
                Success = account != null,
                Output = loginMessage
            };
        }

        // Kiểm tra đăng nhập, whitelist và phân quyền trước khi thực thi lệnh
        private static Message HandleCommand(
            Message request,
            ClientSession session,
            int threadId,
            Action<string> log)
        {
            log($"Client {session.EndPoint} (Thread {threadId}) gửi COMMAND: {request.Command} {request.Arguments}".TrimEnd());

            if (!session.IsAuthenticated)
            {
                log($"Thread {threadId}: Từ chối lệnh do chưa đăng nhập");
                return CreateResult(false, "Vui lòng đăng nhập trước!");
            }

            string command = request.Command;
            if (!Command.IsSupported(command))
            {
                return CreateResult(false, "Lệnh không được hỗ trợ");
            }

            if (!Command.CanExecute(session.Role, command))
            {
                log($"Thread {threadId} [{session.Username}]: Bị chặn lệnh '{command}' (không đủ quyền)");
                return CreateResult(false, $"Tài khoản quyền {session.Role} không được phép thực thi lệnh '{command}'!");
            }

            bool execSuccess = Command.Execute(command, request.Arguments, out string execOutput);
            log($"Thread {threadId} [{session.Username}] đã xử lý lệnh '{command}' (Success={execSuccess})");
            return CreateResult(execSuccess, execOutput);
        }

        // Tạo thông điệp phản hồi dạng RESULT dùng chung
        private static Message CreateResult(bool success, string output)
        {
            return new Message
            {
                Type = "RESULT",
                Success = success,
                Output = output
            };
        }
    }
}
