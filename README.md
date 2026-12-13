# 🖥️ Remote Command Execution

## 📖 Giới thiệu

Dự án mô phỏng mô hình **Client–Server** cho phép client gửi các lệnh hệ thống trong danh sách cho phép tới server qua **TCP đa luồng** và nhận kết quả trả về. Đây là đồ án học tập nhằm tìm hiểu lập trình mạng, xử lý đa luồng, giao tiếp JSON qua socket và xây dựng giao diện Windows Forms.

> ⚠️ **Chỉ sử dụng trên máy tính của bạn hoặc trong môi trường lab được cho phép.** Chương trình có khả năng thực thi lệnh trên máy chạy server. Không mở cổng server ra Internet hoặc sử dụng để truy cập, điều khiển thiết bị khi chưa được chủ sở hữu cho phép. Giao tiếp hiện chưa được mã hóa; không gửi thông tin nhạy cảm qua kết nối này.

## ✨ Tính năng

- Giao diện Windows Forms riêng cho **Server** và **Client**.
- Server lắng nghe kết nối TCP theo địa chỉ IP và cổng do người dùng cấu hình, hỗ trợ nhiều client kết nối đồng thời bằng đa luồng (`Thread`).
- **Bảo mật đăng nhập:**
  - Server cho phép đặt **Username** và **Password** tùy ý khi khởi động (ẩn ký tự mật khẩu khi nhập).
  - Client phải đăng nhập đúng tài khoản và mật khẩu mới được phép gửi lệnh.
  - Tự động ngắt kết nối nếu đăng nhập sai quá 3 lần trong một phiên kết nối.
- **Giao diện quản lý:**
  - Server hiển thị trạng thái hoạt động, danh sách **Connected Clients** (`IP:Port`) và **Server Logs** theo thời gian thực.
  - Client tự động phát hiện khi Server ngừng hoạt động để cập nhật lại giao diện về trạng thái ngắt kết nối.
- **Các lệnh được hỗ trợ:**
  - `hostname` — tên máy đang chạy server.
  - `dir` — liệt kê tệp và thư mục tại thư mục chạy ứng dụng server.
  - `ipconfig` — thông tin cấu hình mạng trên Windows.
  - `whoami` — tên người dùng hiện tại trên máy server.
  - `sysinfo` — thông tin hệ điều hành, số nhân CPU và thời gian hoạt động (uptime).
  - `tasklist` — liệt kê các tiến trình đang chạy (tối đa 30 tiến trình đầu tiên kèm PID).
  - `time` — ngày giờ hiện tại trên máy server.

Các lệnh ngoài danh sách trên sẽ bị server từ chối với thông báo không được hỗ trợ.

## 🧰 Công nghệ

- C# và .NET 10 (`net10.0-windows`).
- Windows Forms.
- TCP (`TcpListener`, `TcpClient`) và đa luồng (`System.Threading.Thread`).
- `System.Text.Json` để tuần tự hóa thông điệp JSON.

## 🗂️ Cấu trúc dự án

```text
.
├── Build/                          # Bản build thực thi (.exe) cho Server và Client
├── Client/                         # Ứng dụng Windows Forms phía client
├── Server/                         # Ứng dụng Windows Forms phía server
├── Shared/                         # Kiểu thông điệp dùng chung
├── Reports/                        # Tài liệu báo cáo
├── Slides/                         # Slide thuyết trình
├── RemoteCommandExecution.slnx     # Solution
└── README.md
```

## ⚙️ Cài đặt

### Yêu cầu

- Windows.
- .NET 10 SDK có hỗ trợ Windows Desktop / Windows Forms (chỉ cần khi build từ mã nguồn; bản trong `Build/` đã đóng gói sẵn self-contained).
- Git (nếu muốn clone repository).

### Clone và build

```bash
git clone https://github.com/pvb-05/remote-command-execution.git
cd remote-command-execution
dotnet build RemoteCommandExecution.slnx
```

## 🚀 Cách sử dụng

Bạn có thể chạy trực tiếp file `.exe` trong `Build/Server/Server.exe` và `Build/Client/Client.exe`, hoặc chạy từ mã nguồn:

1. Chạy project `Server` trên máy bạn sở hữu hoặc máy lab được cấp phép:

   ```bash
   dotnet run --project Server/Server.csproj
   ```

2. Trên giao diện Server, nhập địa chỉ IP (ví dụ `127.0.0.1`), Port (ví dụ `5000`), Username và Password; nhấn **Start**.
3. Chạy project `Client`:

   ```bash
   dotnet run --project Client/Client.csproj
   ```

4. Nhập đúng IP, Port, Username và Password đã cấu hình ở Server, sau đó nhấn **Connect**.
5. Chọn một lệnh trong danh sách và nhấn **Send Command** để xem kết quả. Có thể mở nhiều cửa sổ Client cùng lúc để kiểm chứng xử lý đa luồng.

> Khi thử nghiệm qua mạng nội bộ, chỉ kết nối các thiết bị bạn được phép quản lý. Không cấu hình port forwarding hay phơi bày server trực tiếp ra Internet.

## 🏗️ Kiến trúc và luồng hoạt động

1. Server khởi tạo `TcpListener` theo IP/Port cấu hình và lắng nghe kết nối trên luồng nền.
2. Khi có Client kết nối, Server tạo một `Thread` riêng (`ClientHandler.Handle`) để phục vụ Client đó và cập nhật danh sách **Connected Clients**.
3. Client gửi thông điệp JSON theo từng dòng (`LOGIN`, `COMMAND`).
4. Server xác thực thông tin đăng nhập; nếu hợp lệ mới cho phép thực thi các lệnh thuộc whitelist trong `Command.cs` và trả kết quả về Client.
5. Client hiển thị kết quả lên giao diện và theo dõi trạng thái kết nối định kỳ để xử lý khi Server dừng đột ngột.

## 🔌 Giao thức thông điệp

Giao tiếp sử dụng TCP với mỗi thông điệp JSON trên một dòng (`Shared/Message.cs`), gồm các trường `Type`, `Command`, `Success`, `Output`, `Username` và `Password`:

- **Đăng nhập:** Client gửi `Type: "LOGIN"` -> Server phản hồi `Type: "LOGIN_RESULT"` kèm `Success` và `Output`.
- **Thực thi lệnh:** Client gửi `Type: "COMMAND"` -> Server phản hồi `Type: "RESULT"` kèm `Success` và `Output`.

Kết nối hiện không mã hóa dữ liệu, chỉ phù hợp cho mục đích học tập và thử nghiệm nội bộ.

## 👤 Tác giả

**Phan Văn Bắc**  
Email: [phanvanbac15112005@gmail.com](mailto:phanvanbac15112005@gmail.com)

## 📚 Tài liệu tham khảo và giấy phép

- [Tài liệu .NET](https://learn.microsoft.com/dotnet/)
- [Tài liệu Windows Forms](https://learn.microsoft.com/dotnet/desktop/winforms/)
- Repository chưa nêu giấy phép. Vui lòng liên hệ tác giả trước khi sử dụng hoặc phân phối lại ngoài phạm vi học tập.
