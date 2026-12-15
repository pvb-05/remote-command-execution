using System.Net.Sockets;
using System.Text.Json;
using Message = Shared.Message;

namespace Server
{
    // Lớp xử lý giao tiếp JSON, xác thực và thực thi lệnh cho một Client
    public class ClientHandler
    {
        // Vòng lặp chính tiếp nhận và phản hồi thông điệp của một Client
        public static void Handle(TcpClient client, Action<string> log, Authentication auth)
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            log("Thread " + threadId + " bắt đầu xử lý Client.");

            bool isAuthenticated = false;
            int failedAttempts = 0;
            const int MaxFailedAttempts = 3;

            try
            {
                // Mở luồng đọc/ghi dữ liệu JSON theo từng dòng
                NetworkStream stream = client.GetStream();
                stream.ReadTimeout = 300000;

                StreamReader reader = new StreamReader(stream);
                StreamWriter writer = new StreamWriter(stream);
                writer.AutoFlush = true;

                // Nhận dữ liệu liên tục từ Client
                while (true)
                {
                    string data = reader.ReadLine();

                    // Client ngắt kết nối
                    if (data == null)
                    {
                        break;
                    }

                    log("Client tại Thread " + threadId + " gửi: " + data);

                    Message response = new Message();

                    try
                    {
                        // Giải mã chuỗi JSON thành đối tượng Message
                        Message request = JsonSerializer.Deserialize<Message>(data);

                        if (request == null)
                        {
                            response.Type = "RESULT";
                            response.Success = false;
                            response.Output = "Yêu cầu không hợp lệ";
                        }
                        else if (request.Type == "LOGIN")
                        {
                            // Xử lý yêu cầu đăng nhập và giới hạn tối đa 3 lần sai
                            bool result = auth.Login(request.Username, request.Password);

                            response.Type = "LOGIN_RESULT";
                            response.Success = result;

                            if (result)
                            {
                                isAuthenticated = true;
                                failedAttempts = 0;
                                response.Output = "Đăng nhập thành công";
                                log("Thread " + threadId + ": Đăng nhập thành công");
                            }
                            else
                            {
                                isAuthenticated = false;
                                failedAttempts++;

                                if (failedAttempts >= MaxFailedAttempts)
                                {
                                    response.Output = "Sai tài khoản hoặc mật khẩu quá 3 lần. Ngắt kết nối!";
                                    log("Thread " + threadId + ": Đăng nhập sai quá 3 lần -> Ngắt kết nối");
                                    writer.WriteLine(JsonSerializer.Serialize(response));
                                    break;
                                }

                                response.Output = $"Sai tài khoản hoặc mật khẩu (còn {MaxFailedAttempts - failedAttempts} lần thử)";
                                log("Thread " + threadId + ": Đăng nhập thất bại");
                            }
                        }
                        else if (request.Type == "COMMAND")
                        {
                            // Chỉ cho phép thực thi lệnh sau khi đã đăng nhập
                            if (!isAuthenticated)
                            {
                                response.Type = "RESULT";
                                response.Success = false;
                                response.Output = "Vui lòng đăng nhập trước!";
                                log("Thread " + threadId + ": Từ chối lệnh do chưa đăng nhập");
                            }
                            else
                            {
                                string command = request.Command;

                                // Kiểm tra lệnh có thuộc whitelist trước khi thực thi
                                if (Command.IsSupported(command))
                                {
                                    response.Type = "RESULT";
                                    response.Output = Command.Execute(command);
                                    response.Success = true;
                                    log("Thread " + threadId + " đã xử lý lệnh: " + command);
                                }
                                else
                                {
                                    response.Type = "RESULT";
                                    response.Output = "Lệnh không được hỗ trợ";
                                    response.Success = false;
                                }
                            }
                        }
                        else
                        {
                            response.Type = "RESULT";
                            response.Success = false;
                            response.Output = "Loại yêu cầu không hợp lệ";
                        }
                    }
                    catch (JsonException)
                    {
                        response.Type = "RESULT";
                        response.Success = false;
                        response.Output = "JSON không hợp lệ";
                    }

                    // Tuần tự hóa kết quả thành JSON và gửi về Client
                    string json = JsonSerializer.Serialize(response);
                    writer.WriteLine(json);
                }
            }
            catch (Exception ex)
            {
                log("Lỗi Thread " + threadId + ": " + ex.Message);
            }
            finally
            {
                // Đóng kết nối và giải phóng phiên làm việc của Client
                client.Close();
                log("Client tại Thread " + threadId + " đã ngắt kết nối");
            }
        }
    }
}
