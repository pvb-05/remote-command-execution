namespace Server;

public partial class Form1 : Form
{
    private readonly Authentication auth = new Authentication();
    private readonly string currentAdminUsername;
    private TcpServer? server;

    // Cờ báo hiệu người quản trị bấm Đăng xuất để quay lại màn hình đăng nhập
    public bool LogoutRequested { get; private set; } = false;

    // Bảng màu NetGate (Light Mode)
    private static readonly Color NetGateBlue = Color.FromArgb(29, 108, 163);
    private static readonly Color NetGateBlueHover = Color.FromArgb(37, 126, 188);
    private static readonly Color DisabledBg = Color.FromArgb(203, 213, 225);
    private static readonly Color DisabledFg = Color.FromArgb(100, 116, 139);

    // Khởi tạo giao diện Bảng giám sát Server và nạp danh sách tài khoản
    public Form1(string adminUsername = "admin")
    {
        InitializeComponent();
        currentAdminUsername = adminUsername;
        lblAdminSession.Text = $"Tài khoản: {adminUsername} (Quản trị viên) | Đã xác thực";

        SetupButtonColor(btnStart, NetGateBlue);
        SetupButtonColor(btnStop, NetGateBlue);
        SetupButtonColor(btnApprove, NetGateBlue);
        SetupButtonColor(btnReject, NetGateBlue);
        SetupButtonColor(btnDisconnectClient, NetGateBlue);
        SetupButtonColor(btnRefreshUsers, NetGateBlue);
        SetupButtonColor(btnLockUser, NetGateBlue);
        SetupButtonColor(btnUnlockUser, NetGateBlue);
        SetupButtonColor(btnDeleteUser, NetGateBlue);
        SetupButtonColor(btnLogout, NetGateBlue);

        tabMain.SelectedIndexChanged += (s, e) =>
        {
            if (tabMain.SelectedTab == tabUsers)
            {
                RefreshUsersGrid();
            }
        };

        RefreshUsersGrid();
    }

    // Khởi động TCP Server dùng chung đối tượng Authentication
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

            server = new TcpServer(ip, port, auth, AddLog, OnStartFailed, UpdateClientLists);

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

    // Làm mới danh sách tài khoản từ Authentication
    private void btnRefreshUsers_Click(object? sender, EventArgs e)
    {
        RefreshUsersGrid();
    }

    // Khóa tài khoản đang chọn và ngắt kết nối ngay nếu đang online
    private void btnLockUser_Click(object? sender, EventArgs e)
    {
        string? username = GetSelectedUsername();
        if (username == null)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản trong bảng!");
            return;
        }

        bool ok = auth.SetUserLocked(username, true, currentAdminUsername, out string message);
        if (ok)
        {
            server?.DisconnectUser(username);
            RefreshUsersGrid();
            AddLog($"[Quản trị] Đã khóa tài khoản '{username}'.");
        }
        MessageBox.Show(message);
    }

    // Mở khóa tài khoản đang chọn
    private void btnUnlockUser_Click(object? sender, EventArgs e)
    {
        string? username = GetSelectedUsername();
        if (username == null)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản trong bảng!");
            return;
        }

        bool ok = auth.SetUserLocked(username, false, currentAdminUsername, out string message);
        if (ok)
        {
            RefreshUsersGrid();
            AddLog($"[Quản trị] Đã mở khóa tài khoản '{username}'.");
        }
        MessageBox.Show(message);
    }

    // Xác nhận và xóa tài khoản đang chọn, đồng thời ngắt kết nối nếu đang online
    private void btnDeleteUser_Click(object? sender, EventArgs e)
    {
        string? username = GetSelectedUsername();
        if (username == null)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản trong bảng!");
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa tài khoản '{username}'?",
            "Xác nhận xóa tài khoản",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        bool ok = auth.DeleteUser(username, currentAdminUsername, out string message);
        if (ok)
        {
            server?.DisconnectUser(username);
            RefreshUsersGrid();
            AddLog($"[Quản trị] Đã xóa tài khoản '{username}'.");
        }
        MessageBox.Show(message);
    }

    // Lấy Username của dòng đang được chọn trong DataGridView
    private string? GetSelectedUsername()
    {
        if (dgvUsers.SelectedRows.Count == 0)
        {
            return null;
        }

        return dgvUsers.SelectedRows[0].Cells[0].Value?.ToString();
    }

    // Tải lại danh sách tài khoản lên DataGridView
    private void RefreshUsersGrid()
    {
        string? selectedUsername = GetSelectedUsername();
        dgvUsers.Rows.Clear();

        List<UserSummary> users = auth.GetAllUsers();
        foreach (UserSummary u in users)
        {
            string status = u.IsLocked ? "Đã khóa" : "Hoạt động";
            int rowIndex = dgvUsers.Rows.Add(u.Username, u.Role, status);

            if (selectedUsername != null &&
                u.Username.Equals(selectedUsername, StringComparison.OrdinalIgnoreCase))
            {
                dgvUsers.Rows[rowIndex].Selected = true;
            }
        }

        lblUsersCount.Text = $"DANH SÁCH TÀI KHOẢN ({users.Count})";
    }

    // Chuyển đổi trạng thái giao diện khi Server chạy hoặc dừng
    private void SetRunningUI(bool running)
    {
        lblStatus.Text = running ? "⬤ Server đang hoạt động" : "⬤ Server chưa hoạt động";
        lblStatus.ForeColor = running ? Color.FromArgb(22, 163, 74) : Color.FromArgb(100, 116, 139);

        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        txtServerIP.Enabled = !running;
        txtPort.Enabled = !running;
    }

    // Ghi log sự kiện kèm mốc thời gian và tự động tô màu
    private void AddLog(string message)
    {
        if (txtLogs.InvokeRequired)
        {
            txtLogs.Invoke(new Action(() => AddLog(message)));
            return;
        }

        string time = DateTime.Now.ToString("HH:mm:ss");

        Color logColor = Color.FromArgb(30, 41, 59);
        if (message.Contains("Lỗi", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("Bị chặn", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("thất bại", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("Success=False", StringComparison.OrdinalIgnoreCase))
        {
            logColor = Color.FromArgb(220, 38, 38);
        }
        else if (message.Contains("Thành công", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("đã chấp nhận", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("hoàn tất TLS", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("đang chạy", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("Success=True", StringComparison.OrdinalIgnoreCase))
        {
            logColor = Color.FromArgb(22, 163, 74);
        }
        else if (message.Contains("chờ duyệt", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("ngắt kết nối", StringComparison.OrdinalIgnoreCase) ||
                 message.Contains("đã dừng", StringComparison.OrdinalIgnoreCase))
        {
            logColor = Color.FromArgb(217, 119, 6);
        }

        txtLogs.SelectionStart = txtLogs.TextLength;
        txtLogs.SelectionLength = 0;
        txtLogs.SelectionColor = Color.FromArgb(100, 116, 139);
        txtLogs.AppendText($"[{time}] ");

        txtLogs.SelectionStart = txtLogs.TextLength;
        txtLogs.SelectionLength = 0;
        txtLogs.SelectionColor = logColor;
        txtLogs.AppendText($"{message}{Environment.NewLine}");
        txtLogs.ScrollToCaret();

        if (message.Contains("đăng ký", StringComparison.OrdinalIgnoreCase) ||
            message.Contains("REGISTER", StringComparison.OrdinalIgnoreCase))
        {
            RefreshUsersGrid();
        }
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
        lblPending.Text = $"CHỜ DUYỆT KẾT NỐI ({pending.Count})";
        lblConnected.Text = $"CLIENT ONLINE ({connected.Count})";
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
            button.BackColor = button.Enabled ? activeColor : DisabledBg;
            button.ForeColor = button.Enabled ? Color.White : DisabledFg;
        }

        button.FlatAppearance.MouseOverBackColor = NetGateBlueHover;
        ApplyColor();
        button.EnabledChanged += (s, e) => ApplyColor();
    }
}
