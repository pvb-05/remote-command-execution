using System.Net.Sockets;
using Message = Shared.Message;

namespace Client;

public partial class Form1 : Form
{
    private TCPClient client = new TCPClient();

    // Timer kiểm tra trạng thái kết nối định kỳ
    private System.Windows.Forms.Timer connectionTimer = new System.Windows.Forms.Timer();
    private int connectionGeneration = 0;

    // Bảng màu NetGate (Light Mode) đồng bộ với Server
    private static readonly Color NetGateBlue = Color.FromArgb(29, 108, 163);
    private static readonly Color NetGateBlueHover = Color.FromArgb(37, 126, 188);
    private static readonly Color DisabledBg = Color.FromArgb(203, 213, 225);
    private static readonly Color DisabledFg = Color.FromArgb(100, 116, 139);

    // Khởi tạo giao diện Client và cấu hình lệnh mặc định
    public Form1()
    {
        InitializeComponent();
        lstCommands.SelectedIndex = 0;
        txtCommand.Text = lstCommands.SelectedItem?.ToString() ?? "";

        SetupButtonColor(btnConnect, NetGateBlue);
        SetupButtonColor(btnDisconnect, NetGateBlue);
        SetupButtonColor(btnSend, NetGateBlue);
        SetupButtonColor(btnClear, NetGateBlue);

        connectionTimer.Interval = 1000;
        connectionTimer.Tick += ConnectionTimer_Tick;
    }

    // Kết nối TCP, hiển thị IP/Port cục bộ, chờ Server duyệt và mở FormLogin
    private async void btnConnect_Click(object sender, EventArgs e)
    {
        connectionGeneration++;
        int myGeneration = connectionGeneration;

        try
        {
            string ip = txtServerIP.Text.Trim();
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Port phải là số nguyên từ 1 đến 65535!");
                return;
            }

            btnConnect.Enabled = false;
            lblStatus.Text = "⬤ Đang kết nối và chờ Server duyệt...";
            lblStatus.ForeColor = Color.FromArgb(217, 119, 6);

            // Kết nối TCP và hiển thị IP/Port cục bộ của Client
            await Task.Run(() => client.Connect(ip, port));
            if (myGeneration != connectionGeneration) return;

            UpdateClientEndpointLabel(client.LocalEndPoint);
            btnDisconnect.Enabled = true;

            // Chờ Server bấm Chấp nhận hoặc Từ chối trên luồng nền để không treo giao diện
            string approvalMessage = "";
            bool approved = await Task.Run(() => client.WaitForApproval(out approvalMessage));
            if (myGeneration != connectionGeneration) return;

            if (!approved)
            {
                ResetDisconnectedUI();
                MessageBox.Show(approvalMessage);
                return;
            }

            // Server đã chấp nhận -> cập nhật trạng thái rồi mở Form đăng nhập riêng
            lblStatus.Text = "⬤ Đã được duyệt - Chờ đăng nhập...";
            lblStatus.ForeColor = NetGateBlue;

            using (FormLogin loginForm = new FormLogin(client))
            {
                if (loginForm.ShowDialog(this) == DialogResult.OK)
                {
                    if (myGeneration != connectionGeneration) return;

                    lblStatus.Text = "⬤ Đã kết nối";
                    lblStatus.ForeColor = Color.FromArgb(22, 163, 74);

                    string roleText = loginForm.LoggedInRole == "Admin" ? "Quản trị viên - Admin" : "Người dùng - User";
                    lblUserSession.Text = $"Tài khoản: {loginForm.LoggedInUsername} ({roleText}) | Đã xác thực";
                    lblUserSession.ForeColor = Color.FromArgb(134, 239, 172);

                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;
                    btnSend.Enabled = true;

                    connectionTimer.Start();
                }
                else
                {
                    if (myGeneration == connectionGeneration)
                    {
                        ResetDisconnectedUI();
                    }
                }
            }
        }
        catch (SocketException)
        {
            if (myGeneration != connectionGeneration) return;
            ResetDisconnectedUI();
            MessageBox.Show("Không thể kết nối tới Server. Vui lòng kiểm tra lại IP/Port hoặc đảm bảo Server đã bấm Start!");
        }
        catch (Exception ex)
        {
            if (myGeneration != connectionGeneration) return;
            ResetDisconnectedUI();
            MessageBox.Show("Lỗi kết nối: " + ex.Message);
        }
    }

    // Ngắt kết nối khỏi Server
    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        connectionGeneration++;
        connectionTimer.Stop();
        ResetDisconnectedUI();
    }

    // Tự động điền tên lệnh vào ô nhập khi chọn từ danh sách
    private void lstCommands_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstCommands.SelectedItem != null)
        {
            txtCommand.Text = lstCommands.SelectedItem.ToString()!;
        }
    }

    // Gửi lệnh đã nhập/chọn kèm tham số tới Server và hiển thị lên Terminal
    private async void btnSend_Click(object sender, EventArgs e)
    {
        try
        {
            string command = txtCommand.Text.Trim();
            if (string.IsNullOrEmpty(command))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập tên lệnh!");
                txtCommand.Focus();
                return;
            }

            string arguments = txtArguments.Text.Trim();

            btnSend.Enabled = false;
            Message response = await Task.Run(() => client.SendCommand(command, arguments));
            btnSend.Enabled = true;

            string cmdDisplay = string.IsNullOrEmpty(arguments) ? command : $"{command} {arguments}";
            txtResult.AppendText($"> {cmdDisplay}{Environment.NewLine}{response.Output}{Environment.NewLine}{Environment.NewLine}");
            txtResult.ScrollToCaret();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi: " + ex.Message);
            connectionTimer.Stop();
            ResetDisconnectedUI();
        }
    }

    // Xóa toàn bộ nội dung trên màn hình Terminal
    private void btnClear_Click(object sender, EventArgs e)
    {
        txtResult.Clear();
    }

    // Phát hiện khi Server ngắt kết nối đột ngột để cập nhật giao diện
    private void ConnectionTimer_Tick(object? sender, EventArgs e)
    {
        if (!client.IsConnected)
        {
            connectionTimer.Stop();
            ResetDisconnectedUI();
            MessageBox.Show("Server đã ngắt kết nối!");
        }
    }

    // Tách và hiển thị IP, Port cục bộ của Client lên giao diện
    private void UpdateClientEndpointLabel(string endpoint)
    {
        if (string.IsNullOrEmpty(endpoint))
        {
            lblClientEndpoint.Text = "Client IP: --- | Client Port: ---";
            return;
        }

        int lastColon = endpoint.LastIndexOf(':');
        if (lastColon > 0)
        {
            string clientIp = endpoint.Substring(0, lastColon);
            string clientPort = endpoint.Substring(lastColon + 1);
            lblClientEndpoint.Text = $"Client IP: {clientIp} | Client Port: {clientPort}";
        }
        else
        {
            lblClientEndpoint.Text = $"Client: {endpoint}";
        }
    }

    // Đưa giao diện Client về trạng thái chưa kết nối
    private void ResetDisconnectedUI()
    {
        client.Disconnect();
        lblStatus.Text = "⬤ Chưa kết nối";
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblClientEndpoint.Text = "Client IP: --- | Client Port: ---";
        lblUserSession.Text = "Tài khoản: Chưa đăng nhập";
        lblUserSession.ForeColor = Color.FromArgb(186, 230, 253);

        btnConnect.Enabled = true;
        btnDisconnect.Enabled = false;
        btnSend.Enabled = false;
    }

    // Tự động đổi màu nền nút sang xám nhạt khi bị vô hiệu hóa để dễ đọc
    private static void SetupButtonColor(Button button, Color activeColor)
    {
        void ApplyColor()
        {
            button.BackColor = button.Enabled ? activeColor : DisabledBg;
            button.ForeColor = button.Enabled ? Color.White : DisabledFg;
        }

        button.FlatAppearance.MouseOverBackColor = NetGateBlueHover;
        ApplyColor();
        button.EnabledChanged += (s, e) => ApplyColor();
    }
}
