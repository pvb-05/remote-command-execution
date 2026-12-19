using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Message = Shared.Message;

namespace Client
{
    // Lớp xử lý kết nối TCP và trao đổi thông điệp JSON phía Client
    public class TCPClient
    {
        private TcpClient? client;
        private NetworkStream? stream;
        private StreamReader? reader;
        private StreamWriter? writer;

        // Lấy địa chỉ IP:Port cục bộ của máy Client sau khi kết nối (chuẩn hóa IPv4)
        public string LocalEndPoint
        {
            get
            {
                if (client?.Client?.LocalEndPoint is IPEndPoint ep)
                {
                    IPAddress addr = ep.Address.IsIPv4MappedToIPv6 ? ep.Address.MapToIPv4() : ep.Address;
                    return $"{addr}:{ep.Port}";
                }
                return client?.Client?.LocalEndPoint?.ToString() ?? "";
            }
        }

        // Kiểm tra kết nối TCP với Server còn hoạt động hay không
        public bool IsConnected
        {
            get
            {
                try
                {
                    if (client == null || client.Client == null || !client.Connected)
                        return false;

                    // Kiểm tra xem Server đã đóng kết nối (FIN) chưa
                    return !(client.Client.Poll(0, SelectMode.SelectRead) && client.Client.Available == 0);
                }
                catch
                {
                    return false;
                }
            }
        }

        // Thiết lập kết nối TCP tới Server và khởi tạo luồng đọc/ghi dữ liệu
        public void Connect(string ip, int port)
        {
            client = new TcpClient();
            client.Connect(ip, port);

            stream = client.GetStream();
            stream.ReadTimeout = 60000; // Chờ tối đa 60s để Admin phía Server duyệt kết nối
            stream.WriteTimeout = 5000;

            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }

        // Chờ tín hiệu Chấp nhận hoặc Từ chối từ phía Server
        public bool WaitForApproval(out string message)
        {
            if (reader == null || stream == null)
            {
                message = "Chưa thiết lập kết nối!";
                return false;
            }

            string? result = reader.ReadLine();
            if (result == null)
            {
                message = "Server đã ngắt kết nối!";
                return false;
            }

            Message? response = JsonSerializer.Deserialize<Message>(result);
            if (response == null)
            {
                message = "Phản hồi duyệt kết nối không hợp lệ!";
                return false;
            }

            // Tăng giới hạn thời gian đọc (30s) để không cắt sớm lệnh Server timeout 15s
            stream.ReadTimeout = 30000;
            message = response.Output;
            return response.Type == "CONNECT_ACCEPTED" && response.Success;
        }

        // Gửi thông điệp đăng ký tài khoản mới (quyền User) tới Server
        public Message Register(string username, string password)
        {
            Message request = new Message
            {
                Type = "REGISTER",
                Username = username,
                Password = password
            };

            Message response = SendRequest(request);
            if (response.Type != "REGISTER_RESULT")
            {
                throw new Exception("Phản hồi đăng ký không hợp lệ");
            }

            return response;
        }

        // Gửi thông điệp đăng nhập LOGIN và nhận kết quả xác thực từ Server
        public Message Login(string username, string password)
        {
            Message request = new Message
            {
                Type = "LOGIN",
                Username = username,
                Password = password
            };

            Message response = SendRequest(request);
            if (response.Type != "LOGIN_RESULT")
            {
                throw new Exception("Phản hồi đăng nhập không hợp lệ");
            }

            return response;
        }

        // Gửi yêu cầu thực thi lệnh COMMAND kèm tham số và nhận kết quả trả về
        public Message SendCommand(string command, string arguments = "")
        {
            Message request = new Message
            {
                Type = "COMMAND",
                Command = command,
                Arguments = arguments
            };

            return SendRequest(request);
        }

        // Đóng kết nối TCP hiện tại
        public void Disconnect()
        {
            client?.Close();
            client = null;
            stream = null;
            reader = null;
            writer = null;
        }

        // Hàm dùng chung để gửi một Message JSON và đọc phản hồi từ Server
        private Message SendRequest(Message request)
        {
            if (writer == null || reader == null)
            {
                throw new Exception("Chưa kết nối tới Server");
            }

            writer.WriteLine(JsonSerializer.Serialize(request));

            string? result = reader.ReadLine();
            if (result == null)
            {
                throw new Exception("Server đã ngắt kết nối");
            }

            Message? response = JsonSerializer.Deserialize<Message>(result);
            if (response == null)
            {
                throw new Exception("Phản hồi không hợp lệ");
            }

            return response;
        }
    }
}
