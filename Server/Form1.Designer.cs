namespace Server;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        pnlTopBar = new Panel();
        lblAdminSession = new Label();
        btnLogout = new Button();
        lbServerIP = new Label();
        txtServerIP = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatus = new Label();
        lblPending = new Label();
        lstPendingClients = new ListBox();
        btnApprove = new Button();
        btnReject = new Button();
        lblConnected = new Label();
        lstConnectedClients = new ListBox();
        btnDisconnectClient = new Button();
        lblLogs = new Label();
        txtLogs = new RichTextBox();
        pnlTopBar.SuspendLayout();
        SuspendLayout();

        // pnlTopBar
        pnlTopBar.BackColor = Color.WhiteSmoke;
        pnlTopBar.Controls.Add(btnLogout);
        pnlTopBar.Controls.Add(lblAdminSession);
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(800, 42);

        // lblAdminSession
        lblAdminSession.AutoSize = true;
        lblAdminSession.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAdminSession.ForeColor = Color.FromArgb(22, 101, 52);
        lblAdminSession.Location = new Point(20, 11);
        lblAdminSession.Name = "lblAdminSession";
        lblAdminSession.Size = new Size(320, 21);
        lblAdminSession.Text = "Tài khoản: admin (Quản trị viên) | Đã xác thực";

        // btnLogout
        btnLogout.Location = new Point(680, 7);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(100, 28);
        btnLogout.TabIndex = 0;
        btnLogout.Text = "Đăng xuất";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;

        // lbServerIP
        lbServerIP.AutoSize = true;
        lbServerIP.Location = new Point(20, 56);
        lbServerIP.Name = "lbServerIP";
        lbServerIP.Size = new Size(66, 20);
        lbServerIP.Text = "Server IP";

        // txtServerIP
        txtServerIP.Location = new Point(20, 82);
        txtServerIP.Name = "txtServerIP";
        txtServerIP.Size = new Size(370, 27);
        txtServerIP.TabIndex = 1;
        txtServerIP.Text = "127.0.0.1";

        // lblPort
        lblPort.AutoSize = true;
        lblPort.Location = new Point(410, 56);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(35, 20);
        lblPort.Text = "Port";

        // txtPort
        txtPort.Location = new Point(410, 82);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(370, 27);
        txtPort.TabIndex = 2;
        txtPort.Text = "5000";

        // btnStart
        btnStart.BackColor = Color.FromArgb(34, 139, 87);
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(20, 124);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(370, 38);
        btnStart.TabIndex = 3;
        btnStart.Text = "Start";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;

        // btnStop
        btnStop.BackColor = Color.FromArgb(220, 68, 55);
        btnStop.Enabled = false;
        btnStop.FlatAppearance.BorderSize = 0;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.ForeColor = Color.White;
        btnStop.Location = new Point(410, 124);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(370, 38);
        btnStop.TabIndex = 4;
        btnStop.Text = "Stop";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += btnStop_Click;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Location = new Point(20, 174);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(176, 20);
        lblStatus.Text = "⬤ Server chưa hoạt động";

        // lblPending
        lblPending.AutoSize = true;
        lblPending.Location = new Point(20, 206);
        lblPending.Name = "lblPending";
        lblPending.Size = new Size(135, 20);
        lblPending.Text = "Chờ duyệt kết nối";

        // lstPendingClients
        lstPendingClients.FormattingEnabled = true;
        lstPendingClients.ItemHeight = 20;
        lstPendingClients.Location = new Point(20, 232);
        lstPendingClients.Name = "lstPendingClients";
        lstPendingClients.Size = new Size(370, 124);
        lstPendingClients.TabIndex = 5;

        // btnApprove
        btnApprove.BackColor = Color.FromArgb(34, 139, 87);
        btnApprove.FlatAppearance.BorderSize = 0;
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.ForeColor = Color.White;
        btnApprove.Location = new Point(20, 364);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(180, 34);
        btnApprove.TabIndex = 6;
        btnApprove.Text = "Chấp nhận";
        btnApprove.UseVisualStyleBackColor = false;
        btnApprove.Click += btnApprove_Click;

        // btnReject
        btnReject.BackColor = Color.FromArgb(220, 68, 55);
        btnReject.FlatAppearance.BorderSize = 0;
        btnReject.FlatStyle = FlatStyle.Flat;
        btnReject.ForeColor = Color.White;
        btnReject.Location = new Point(210, 364);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(180, 34);
        btnReject.TabIndex = 7;
        btnReject.Text = "Từ chối";
        btnReject.UseVisualStyleBackColor = false;
        btnReject.Click += btnReject_Click;

        // lblConnected
        lblConnected.AutoSize = true;
        lblConnected.Location = new Point(410, 206);
        lblConnected.Name = "lblConnected";
        lblConnected.Size = new Size(100, 20);
        lblConnected.Text = "Đang kết nối";

        // lstConnectedClients
        lstConnectedClients.FormattingEnabled = true;
        lstConnectedClients.ItemHeight = 20;
        lstConnectedClients.Location = new Point(410, 232);
        lstConnectedClients.Name = "lstConnectedClients";
        lstConnectedClients.Size = new Size(370, 124);
        lstConnectedClients.TabIndex = 8;

        // btnDisconnectClient
        btnDisconnectClient.BackColor = Color.FromArgb(220, 68, 55);
        btnDisconnectClient.FlatAppearance.BorderSize = 0;
        btnDisconnectClient.FlatStyle = FlatStyle.Flat;
        btnDisconnectClient.ForeColor = Color.White;
        btnDisconnectClient.Location = new Point(410, 364);
        btnDisconnectClient.Name = "btnDisconnectClient";
        btnDisconnectClient.Size = new Size(370, 34);
        btnDisconnectClient.TabIndex = 9;
        btnDisconnectClient.Text = "Ngắt kết nối";
        btnDisconnectClient.UseVisualStyleBackColor = false;
        btnDisconnectClient.Click += btnDisconnectClient_Click;

        // lblLogs
        lblLogs.AutoSize = true;
        lblLogs.Location = new Point(20, 412);
        lblLogs.Name = "lblLogs";
        lblLogs.Size = new Size(85, 20);
        lblLogs.Text = "Server Logs";

        // txtLogs
        txtLogs.BackColor = SystemColors.Window;
        txtLogs.ForeColor = Color.DimGray;
        txtLogs.Location = new Point(20, 438);
        txtLogs.Name = "txtLogs";
        txtLogs.ReadOnly = true;
        txtLogs.Size = new Size(760, 165);
        txtLogs.TabIndex = 10;
        txtLogs.Text = "";

        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 623);
        Controls.Add(pnlTopBar);
        Controls.Add(txtLogs);
        Controls.Add(lblLogs);
        Controls.Add(btnDisconnectClient);
        Controls.Add(lstConnectedClients);
        Controls.Add(lblConnected);
        Controls.Add(btnReject);
        Controls.Add(btnApprove);
        Controls.Add(lstPendingClients);
        Controls.Add(lblPending);
        Controls.Add(lblStatus);
        Controls.Add(btnStop);
        Controls.Add(btnStart);
        Controls.Add(txtPort);
        Controls.Add(lblPort);
        Controls.Add(txtServerIP);
        Controls.Add(lbServerIP);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Remote Command Server - Bảng giám sát";
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTopBar;
    private Label lblAdminSession;
    private Button btnLogout;
    private Label lbServerIP;
    private TextBox txtServerIP;
    private Label lblPort;
    private TextBox txtPort;
    private Button btnStart;
    private Button btnStop;
    private Label lblStatus;
    private Label lblPending;
    private ListBox lstPendingClients;
    private Button btnApprove;
    private Button btnReject;
    private Label lblConnected;
    private ListBox lstConnectedClients;
    private Button btnDisconnectClient;
    private Label lblLogs;
    private RichTextBox txtLogs;
}
