# 🖥️ Remote Command Execution

## 📖 Giới thiệu

Dự án mô phỏng mô hình **Client–Server** cho phép nhiều Client kết nối tới Server qua **TCP đa luồng**, trải qua bước **duyệt kết nối** và **đăng nhập/đăng ký phân quyền**, gửi các lệnh hệ thống thuộc danh sách cho phép (kèm tham số) và nhận kết quả hiển thị trên giao diện Terminal. Đây là đồ án môn **Lập trình mạng** nhằm thực hành Socket TCP, đa luồng, giao tiếp JSON và xây dựng ứng dụng Windows Forms.

> ⚠️ **Chỉ sử dụng trên máy tính của bạn hoặc trong môi trường lab được cho phép.** Chương trình có khả năng thực thi lệnh trên máy chạy Server. Không mở cổng Server ra Internet hoặc sử dụng để truy cập, điều khiển thiết bị khi chưa được chủ sở hữu cho phép. Kênh truyền TCP hiện chưa được mã hóa; không gửi thông tin nhạy cảm qua kết nối này.

## ✨ Tính năng nổi bật

- **Giao diện Windows Forms tách biệt cho Server và Client:**
  - **Server (Đăng nhập Admin & Bảng giám sát):** Khi khởi chạy mở trước `FormAdminLogin` để đăng nhập (hoặc khởi tạo tài khoản Admin đầu tiên nếu `users.json` chưa có Admin); sau khi xác thực mới vào Bảng giám sát (`Form1`) với thanh thông tin phiên Admin + nút **Đăng xuất**, cấu hình IP/Port (`1–65535`), `Start`/`Stop`, quản lý 2 danh sách **Chờ duyệt kết nối** (`Chấp nhận` / `Từ chối`) và **Đang kết nối** (`IP:Port - Username (Role)` kèm nút `Ngắt kết nối`), cùng **Server Logs** theo thời gian thực (không ghi mật khẩu ra log).
  - **Client (Trạm điều khiển):** Có thanh hiển thị phiên tài khoản và vai trò (`Admin` / `User`) đồng bộ với Server; kết nối chỉ cần `Server IP` và `Port`, tự động hiển thị `Client IP` và `Client Port` cục bộ cùng trạng thái chi tiết (*Đang chờ duyệt* -> *Đã được duyệt - Chờ đăng nhập* -> *Đã kết nối*); mở hộp thoại **Đăng nhập / Đăng ký** (`FormLogin`) sau khi được Server duyệt; chọn lệnh trong danh sách **30 lệnh**, nhập `Tham số (Arguments)` và xem kết quả trên màn hình **Terminal** (hỗ trợ nút **Xóa màn hình**); tự động phát hiện khi Server ngừng hoạt động.
  - **Trải nghiệm giao diện:** Các nút chức năng chính ở cả Server và Client sử dụng màu nhấn phân biệt hành động (`Start`/`Chấp nhận`/`Connect` xanh lá, `Stop`/`Từ chối`/`Ngắt kết nối` đỏ cam, `Đăng nhập`/`Send Command` xanh dương) và tự động chuyển nền xám nhạt khi bị vô hiệu hóa để dễ quan sát.
- **Kiểm soát kết nối & Đa luồng:**
  - Mỗi Client kết nối được Server xử lý trên một `Thread` riêng (`ClientHandler.Handle`), tạm dừng chờ duyệt bằng `ManualResetEventSlim` (tối đa 60 giây) và giải phóng tài nguyên khi kết thúc phiên.
- **Quản lý tài khoản & Phân quyền (`users.json` + SHA-256):**
  - Lưu trữ danh sách nhiều tài khoản trong `users.json` tại thư mục chạy Server với mật khẩu băm **SHA-256**.
  - Hỗ trợ **Đăng ký** tài khoản mới (mật khẩu tối thiểu **9 ký tự** gồm chữ hoa, chữ thường, chữ số và ký tự đặc biệt; mặc định quyền `User`) ngay trên `FormLogin` sau khi được Server duyệt kết nối; không dùng tài khoản mẫu yếu mặc định.
  - Phân quyền 2 vai trò: **`Admin`** (chạy toàn bộ 30 lệnh) và **`User`** (chạy 24 lệnh đọc/kiểm tra thông tin, bị chặn 6 lệnh: `kill`, `mkdir`, `rmdir`, `env`, `pwd`, `type`).
  - Chống dò mật khẩu và spam đăng ký: tạm khóa **30 giây** theo cặp `IP + Username` nếu nhập sai quá 3 lần (kể cả qua các phiên kết nối mới), giới hạn số lần đăng ký từ cùng một IP trong 30 giây và tự đặt lại bộ đếm khi Server **Stop / Start**.

## 📋 Danh sách 30 lệnh được hỗ trợ

| Nhóm | Lệnh | Tham số / Ghi chú |
| :--- | :--- | :--- |
| **Hệ thống (7)** | `hostname`, `whoami`, `sysinfo`, `ver`, `uptime`, `env`, `pwd` | Lấy tên máy, người dùng, thông tin Windows, phiên bản, thời gian chạy; `env`, `pwd` *(chỉ dành cho `Admin`)*. |
| **Mạng (9)** | `ipconfig`, `ipconfig_all`, `netstat`, `arp`, `getmac`, `ping`, `nslookup`, `tracert`, `route` | `ping`, `nslookup`, `tracert` yêu cầu nhập tham số IP/tên miền. |
| **Tiến trình & Dịch vụ (6)** | `tasklist`, `ps_count`, `kill`, `services`, `cpu`, `ram` | `tasklist` hiển thị tối đa 30 tiến trình đầu kèm tổng số; `kill` yêu cầu tham số `PID` *(chỉ dành cho `Admin`)*. |
| **Tệp & Thư mục (6)** | `dir`, `tree`, `drives`, `mkdir`, `rmdir`, `type` | `dir` gắn nhãn `[DIR]`/`[FILE]`, `tree` nhận đường dẫn tùy chọn; `mkdir`, `rmdir`, `type` *(chỉ dành cho `Admin`)*; `type` đọc tệp tối đa 50 KB và chặn đọc `users.json`. |
| **Tiện ích (2)** | `time`, `date` | Xem giờ và ngày hiện tại trên máy Server. |

Các lệnh ngoài danh sách trên hoặc vượt quá quyền của tài khoản sẽ bị Server từ chối.

## 🧰 Công nghệ

- C# và .NET 10 (`net10.0-windows` cho WinForms, `net10.0` cho `Shared`).
- Windows Forms.
- TCP (`TcpListener`, `TcpClient`, `NetworkStream`) và đa luồng (`System.Threading.Thread`, `ManualResetEventSlim`).
- `System.Text.Json` để tuần tự hóa thông điệp JSON và lưu `users.json`.
- `System.Security.Cryptography.SHA256` để băm mật khẩu lưu trữ.

## 🗂️ Cấu trúc dự án

```text
.
├── Build/                          # Bản build thực thi (.exe) cho Server và Client
│   ├── Client/Client.exe
│   └── Server/Server.exe
├── Client/                         # Ứng dụng Windows Forms phía Client (Form1, FormLogin, TCPClient)
├── Server/                         # Ứng dụng Windows Forms phía Server (FormAdminLogin, Form1, TcpServer, ClientHandler, Authentication, Command)
├── Shared/                         # Kiểu thông điệp Message dùng chung
├── Reports/                        # Tài liệu báo cáo
├── Slides/                         # Slide thuyết trình
├── RemoteCommandExecution.slnx     # Solution
└── README.md
```

## ⚙️ Cài đặt

### Yêu cầu

- Hệ điều hành Windows.
- .NET 10 SDK có hỗ trợ Windows Desktop / Windows Forms (chỉ cần khi build hoặc chạy từ mã nguồn; bản trong `Build/` đã đóng gói sẵn self-contained).
- Git (nếu muốn clone repository).

### Clone và build

```bash
git clone https://github.com/pvb-05/remote-command-execution.git
cd remote-command-execution
dotnet build RemoteCommandExecution.slnx
```

## 🚀 Cách sử dụng

Bạn có thể chạy trực tiếp tệp thực thi đóng gói sẵn tại [Build/Server/Server.exe](Build/Server/Server.exe) và [Build/Client/Client.exe](Build/Client/Client.exe), hoặc chạy từ mã nguồn:

1. Khởi chạy **Server**:
   ```bash
   dotnet run --project Server/Server.csproj
   ```
   Tại màn hình **Đăng nhập Admin** (`FormAdminLogin`), khởi tạo tài khoản Admin đầu tiên (nếu `users.json` chưa có Admin) hoặc đăng nhập bằng tài khoản Admin hiện có (mật khẩu tối thiểu 9 ký tự gồm chữ hoa, chữ thường, số và ký tự đặc biệt). Sau khi vào **Bảng giám sát**, nhập `Server IP` (ví dụ `127.0.0.1`), `Port` (ví dụ `5000`) rồi nhấn **Start**. Tài khoản `User` mới có thể tự đăng ký qua hộp thoại đăng nhập phía Client sau khi được Server duyệt.
2. Khởi chạy **Client** (có thể mở nhiều cửa sổ cùng lúc):
   ```bash
   dotnet run --project Client/Client.csproj
   ```
   Nhập đúng `Server IP`, `Port` và nhấn **Connect**. Lúc này phía Client hiển thị trạng thái chờ duyệt cùng `Client IP / Client Port` cục bộ.
3. Trên giao diện **Server**, chọn Client trong danh sách **Chờ duyệt kết nối** và nhấn **Chấp nhận** (hoặc **Từ chối**).
4. Khi được chấp nhận, hộp thoại **Đăng nhập / Đăng ký** sẽ mở trên Client:
   - Có thể **Đăng nhập** bằng tài khoản hiện có (`Admin` hoặc `User`), hoặc bấm **Đăng ký** để tạo tài khoản mới quyền `User`.
5. Sau khi đăng nhập thành công, chọn lệnh trong danh sách, nhập `Tham số (Arguments)` nếu cần và nhấn **Send Command** để xem kết quả trên màn hình Terminal.

> Khi thử nghiệm qua mạng nội bộ, chỉ kết nối các thiết bị bạn được phép quản lý. Không cấu hình port forwarding hay phơi bày Server trực tiếp ra Internet.

## 🔌 Giao thức thông điệp

Giao tiếp sử dụng TCP với mỗi thông điệp JSON trên một dòng (`Shared/Message.cs`), gồm các trường `Type`, `Command`, `Arguments`, `Success`, `Output`, `Username` và `Password`:

- **Duyệt kết nối:** Server gửi `CONNECT_ACCEPTED` hoặc `CONNECT_REJECTED`.
- **Đăng ký:** Client gửi `REGISTER` -> Server phản hồi `REGISTER_RESULT`.
- **Đăng nhập:** Client gửi `LOGIN` -> Server phản hồi `LOGIN_RESULT`.
- **Thực thi lệnh:** Client gửi `COMMAND` (kèm `Arguments` nếu có) -> Server phản hồi `RESULT`.

## 👤 Tác giả

**Phan Văn Bắc**  
Email: [phanvanbac15112005@gmail.com](mailto:phanvanbac15112005@gmail.com)

## 📚 Tài liệu tham khảo và giấy phép

- [Tài liệu .NET](https://learn.microsoft.com/dotnet/)
- [Tài liệu Windows Forms](https://learn.microsoft.com/dotnet/desktop/winforms/)
- Repository chưa nêu giấy phép. Vui lòng liên hệ tác giả trước khi sử dụng hoặc phân phối lại ngoài phạm vi học tập.
