using System.Net.Sockets;
using System.Text.Json;
using Message = Shared.Message;

namespace Client
{
    // Lớp xử lý kết nối TCP và trao đổi thông điệp JSON phía Client
    public class TCPClient
    {
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;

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

            NetworkStream stream = client.GetStream();

            stream.ReadTimeout = 5000;
            stream.WriteTimeout = 5000;

            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true;
        }

        // Gửi thông điệp đăng nhập LOGIN và nhận kết quả xác thực từ Server
        public Message Login(string username, string password)
        {
            // Tạo yêu cầu đăng nhập
            Message request = new Message();
            request.Type = "LOGIN";
            request.Username = username;
            request.Password = password;

            // Tuần tự hóa thành JSON và gửi đến Server
            string json = JsonSerializer.Serialize(request);
            writer.WriteLine(json);

            // Đọc phản hồi từ Server
            string result = reader.ReadLine();

            if (result == null)
            {
                throw new Exception("Server đã ngắt kết nối");
            }

            // Giải mã JSON thành đối tượng Message
            Message response = JsonSerializer.Deserialize<Message>(result);

            if (response == null || response.Type != "LOGIN_RESULT")
            {
                throw new Exception("Phản hồi đăng nhập không hợp lệ");
            }

            return response;
        }

        // Gửi yêu cầu thực thi lệnh COMMAND và nhận kết quả trả về
        public Message SendCommand(string command)
        {
            Message request = new Message();
            request.Type = "COMMAND";
            request.Command = command;

            // Tuần tự hóa thành JSON và gửi qua luồng TCP
            string json = JsonSerializer.Serialize(request);
            writer.WriteLine(json);

            // Đọc kết quả từ Server
            string result = reader.ReadLine();

            if (result == null)
            {
                throw new Exception("Server đã ngắt kết nối");
            }

            Message response = JsonSerializer.Deserialize<Message>(result);

            if (response == null)
            {
                throw new Exception("Phản hồi không hợp lệ");
            }

            return response;
        }

        // Đóng kết nối TCP hiện tại
        public void Disconnect()
        {
            if (client != null)
            {
                client.Close();
            }
        }
    }
}
