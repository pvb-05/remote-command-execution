using System.Data.Common;
using System.Net.Sockets;
using System.Text.Json;
using Message = Shared.Message;

namespace Server;

public partial class Form1 : Form
{
    private TcpServer server;
    public Form1()
    {
        InitializeComponent();
    }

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

    private void btnStop_Click(object sender, EventArgs e)
    {
        // Stop
        server.Stop();
        lblStatus.Text = "⬤ Server chưa hoạt động";
        lblStatus.ForeColor = Color.DimGray;

        btnStart.Enabled = true;
        btnStop.Enabled = false;
    }

    private void AddLog(string message)
    {
        // Logs
        if (txtLogs.InvokeRequired)
        {
            txtLogs.Invoke(new Action(() => AddLog(message)));
            return;
        }

        string time = DateTime.Now.ToString("HH:mm:ss");

        txtLogs.AppendText(
            "[" + time + "] " + message + Environment.NewLine);
    }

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

    private void UpdateClientList(List<string> endpoints)
    {
        // Nếu bạn có thêm ListBox tên lstClients trên form thì bỏ comment đoạn dưới:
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


