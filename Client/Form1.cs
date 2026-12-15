using Message = Shared.Message;

namespace Client;

public partial class Form1 : Form
{
    private TCPClient client = new TCPClient();

    // Timer kiểm tra trạng thái kết nối định kỳ
    private System.Windows.Forms.Timer connectionTimer = new System.Windows.Forms.Timer();

    // Khởi tạo giao diện Client và cấu hình lệnh mặc định
    public Form1()
    {
        InitializeComponent();
        cmbCommand.SelectedIndex = 0;

        connectionTimer.Interval = 1000; // Kiểm tra mỗi 1 giây
        connectionTimer.Tick += ConnectionTimer_Tick;
    }

    // Xử lý sự kiện nhấn nút Connect để kết nối TCP và đăng nhập
    private void btnConnect_Click(object sender, EventArgs e)
    {
        try
        {
            string ip = txtServerIP.Text;
            int port = int.Parse(txtPort.Text);

            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!");
                return;
            }

            // Kết nối TCP nếu chưa có kết nối mở sẵn
            if (!client.IsConnected)
            {
                client.Connect(ip, port);
            }

            // Gửi yêu cầu đăng nhập đến Server
            Message response = client.Login(username, password);

            if (response.Success)
            {
                lblStatus.Text = "⬤ Đã kết nối";
                lblStatus.ForeColor = Color.LimeGreen;

                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                btnSend.Enabled = true;

                connectionTimer.Start();

                MessageBox.Show("Đăng nhập thành công!");
            }
            else
            {
                MessageBox.Show(response.Output);
            }
        }
        catch (Exception ex)
        {
            client.Disconnect();
            MessageBox.Show("Lỗi kết nối: " + ex.Message);
        }
    }

    // Xử lý sự kiện nhấn nút Disconnect để ngắt kết nối khỏi Server
    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        connectionTimer.Stop();
        ResetDisconnectedUI();

        txtPassword.Clear();
    }

    // Xử lý sự kiện nhấn nút Send Command để gửi lệnh và hiển thị kết quả
    private void btnSend_Click(object sender, EventArgs e)
    {
        try
        {
            string command = cmbCommand.Text.Trim();
            if (string.IsNullOrEmpty(command))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập lệnh!");
                return;
            }

            Message response = client.SendCommand(command);

            txtResult.Text = response.Output;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi: " + ex.Message);

            connectionTimer.Stop();
            ResetDisconnectedUI();
        }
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

    // Đưa giao diện Client về trạng thái chưa kết nối
    private void ResetDisconnectedUI()
    {
        client.Disconnect();
        lblStatus.Text = "⬤ Chưa kết nối";
        lblStatus.ForeColor = Color.Gray;

        btnConnect.Enabled = true;
        btnDisconnect.Enabled = false;
        btnSend.Enabled = false;
    }
}
