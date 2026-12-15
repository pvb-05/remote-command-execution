namespace Server;

public partial class Form1 : Form
{
    private TcpServer server;

    // Khởi tạo giao diện quản lý Server
    public Form1()
    {
        InitializeComponent();
    }

    // Xử lý sự kiện nhấn nút Start để khởi động TCP Server
    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            string ip = txtServerIP.Text.Trim();
            int port = int.Parse(txtPort.Text.Trim());
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập Username và Password Server!");
                return;
            }

            server = new TcpServer(ip, port, username, password, AddLog, OnStartFailed, UpdateClientList);

            // Chạy vòng lặp lắng nghe trên luồng nền để không treo giao diện
            Thread thread = new Thread(() => server.Start());
            thread.IsBackground = true;
            thread.Start();

            lblStatus.Text = "⬤ Server đang hoạt động";
            lblStatus.ForeColor = Color.LimeGreen;

            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }
        catch (Exception ex)
        {
            server?.Stop();
            MessageBox.Show("Lỗi: " + ex.Message);
        }
    }

    // Xử lý sự kiện nhấn nút Stop để dừng Server và ngắt các Client
    private void btnStop_Click(object sender, EventArgs e)
    {
        server.Stop();
        lblStatus.Text = "⬤ Server chưa hoạt động";
        lblStatus.ForeColor = Color.DimGray;

        btnStart.Enabled = true;
        btnStop.Enabled = false;
    }

    // Ghi log sự kiện kèm mốc thời gian lên giao diện một cách an toàn luồng
    private void AddLog(string message)
    {
        if (txtLogs.InvokeRequired)
        {
            txtLogs.Invoke(new Action(() => AddLog(message)));
            return;
        }

        string time = DateTime.Now.ToString("HH:mm:ss");
        txtLogs.AppendText("[" + time + "] " + message + Environment.NewLine);
    }

    // Khôi phục giao diện khi Server khởi động thất bại
    private void OnStartFailed(string error)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => OnStartFailed(error)));
            return;
        }

        lblStatus.Text = "⬤ Server chưa hoạt động";
        lblStatus.ForeColor = Color.DimGray;
        btnStart.Enabled = true;
        btnStop.Enabled = false;
        MessageBox.Show("Không thể khởi động Server: " + error);
    }

    // Cập nhật danh sách Client đang kết nối lên ListBox
    private void UpdateClientList(List<string> endpoints)
    {
        if (lstClients.InvokeRequired)
        {
            lstClients.Invoke(new Action(() => UpdateClientList(endpoints)));
            return;
        }

        lstClients.Items.Clear();
        foreach (var ep in endpoints)
        {
            lstClients.Items.Add(ep);
        }
    }
}
