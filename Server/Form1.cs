namespace Server;

public partial class Form1 : Form
{
    private TcpServer? server;

    // Cờ báo hiệu người quản trị bấm Đăng xuất để quay lại màn hình đăng nhập
    public bool LogoutRequested { get; private set; } = false;

    // Khởi tạo giao diện Bảng giám sát Server và hiển thị tên tài khoản Admin
    public Form1(string adminUsername = "admin")
    {
        InitializeComponent();
        lblAdminSession.Text = $"Tài khoản: {adminUsername} (Quản trị viên) | Đã xác thực";

        SetupButtonColor(btnStart, Color.FromArgb(34, 139, 87));
        SetupButtonColor(btnStop, Color.FromArgb(220, 68, 55));
        SetupButtonColor(btnApprove, Color.FromArgb(34, 139, 87));
        SetupButtonColor(btnReject, Color.FromArgb(220, 68, 55));
        SetupButtonColor(btnDisconnectClient, Color.FromArgb(220, 68, 55));
    }

    // Khởi động TCP Server với IP và Port đã nhập
    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            string ip = txtServerIP.Text.Trim();
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Port phải là số nguyên từ 1 đến 65535!");
                return;
            }

            server = new TcpServer(ip, port, AddLog, OnStartFailed, UpdateClientLists);

            Thread thread = new Thread(() => server.Start())
            {
                IsBackground = true
            };
            thread.Start();

            SetRunningUI(true);
        }
        catch (Exception ex)
        {
            server?.Stop();
            MessageBox.Show("Lỗi: " + ex.Message);
        }
    }

    // Dừng Server và ngắt toàn bộ Client
    private void btnStop_Click(object sender, EventArgs e)
    {
        server?.Stop();
        SetRunningUI(false);
    }

    // Đăng xuất tài khoản Admin, dừng Server và quay lại FormAdminLogin
    private void btnLogout_Click(object sender, EventArgs e)
    {
        server?.Stop();
        SetRunningUI(false);
        LogoutRequested = true;
        Close();
    }

    // Bảo đảm dừng Server sạch sẽ khi người dùng đóng cửa sổ ứng dụng
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        server?.Stop();
        base.OnFormClosing(e);
    }

    // Chấp nhận Client đang được chọn trong danh sách Chờ duyệt
    private void btnApprove_Click(object sender, EventArgs e)
    {
        if (lstPendingClients.SelectedItem == null)
        {
            MessageBox.Show("Vui lòng chọn một Client trong danh sách Chờ duyệt!");
            return;
        }

        server?.ApproveClient(lstPendingClients.SelectedItem.ToString()!);
    }

    // Từ chối Client đang được chọn trong danh sách Chờ duyệt
    private void btnReject_Click(object sender, EventArgs e)
    {
        if (lstPendingClients.SelectedItem == null)
        {
            MessageBox.Show("Vui lòng chọn một Client trong danh sách Chờ duyệt!");
            return;
        }

        server?.RejectClient(lstPendingClients.SelectedItem.ToString()!);
    }

    // Ngắt kết nối Client đang được chọn trong danh sách Đang kết nối
    private void btnDisconnectClient_Click(object sender, EventArgs e)
    {
        if (lstConnectedClients.SelectedItem == null)
        {
            MessageBox.Show("Vui lòng chọn một Client trong danh sách Đang kết nối!");
            return;
        }

        string item = lstConnectedClients.SelectedItem.ToString()!;
        string endpoint = item.Split(" - ")[0];
        server?.DisconnectClient(endpoint);
    }

    // Chuyển đổi trạng thái giao diện khi Server chạy hoặc dừng
    private void SetRunningUI(bool running)
    {
        lblStatus.Text = running ? "⬤ Server đang hoạt động" : "⬤ Server chưa hoạt động";
        lblStatus.ForeColor = running ? Color.LimeGreen : Color.DimGray;

        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        txtServerIP.Enabled = !running;
        txtPort.Enabled = !running;
    }

    // Ghi log sự kiện kèm mốc thời gian lên giao diện
    private void AddLog(string message)
    {
        if (txtLogs.InvokeRequired)
        {
            txtLogs.Invoke(new Action(() => AddLog(message)));
            return;
        }

        string time = DateTime.Now.ToString("HH:mm:ss");
        txtLogs.AppendText($"[{time}] {message}{Environment.NewLine}");
    }

    // Khôi phục giao diện khi Server khởi động thất bại
    private void OnStartFailed(string error)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => OnStartFailed(error)));
            return;
        }

        SetRunningUI(false);
        MessageBox.Show("Không thể khởi động Server: " + error);
    }

    // Cập nhật 2 danh sách Chờ duyệt và Đang kết nối trên giao diện
    private void UpdateClientLists(List<string> pending, List<string> connected)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => UpdateClientLists(pending, connected)));
            return;
        }

        RefreshListBox(lstPendingClients, pending);
        RefreshListBox(lstConnectedClients, connected);
    }

    // Làm mới nội dung ListBox và giữ lại mục đang chọn nếu vẫn còn
    private static void RefreshListBox(ListBox listBox, List<string> items)
    {
        string? selected = listBox.SelectedItem?.ToString();
        listBox.Items.Clear();

        foreach (string item in items)
        {
            listBox.Items.Add(item);
        }

        if (selected != null && listBox.Items.Contains(selected))
        {
            listBox.SelectedItem = selected;
        }
    }

    // Tự động đổi màu nền nút sang xám nhạt khi bị vô hiệu hóa để dễ đọc
    private static void SetupButtonColor(Button button, Color activeColor)
    {
        void ApplyColor()
        {
            button.BackColor = button.Enabled ? activeColor : Color.LightGray;
            button.ForeColor = button.Enabled ? Color.White : Color.DimGray;
        }

        ApplyColor();
        button.EnabledChanged += (s, e) => ApplyColor();
    }
}
