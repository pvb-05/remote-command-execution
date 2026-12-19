namespace Client;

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
        lblUserSession = new Label();
        lbServerIP = new Label();
        txtServerIP = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        lblStatus = new Label();
        lblClientEndpoint = new Label();
        lblCommands = new Label();
        lstCommands = new ListBox();
        lblArguments = new Label();
        txtArguments = new TextBox();
        btnSend = new Button();
        lblResult = new Label();
        btnClear = new Button();
        txtResult = new RichTextBox();
        pnlTopBar.SuspendLayout();
        SuspendLayout();

        // pnlTopBar
        pnlTopBar.BackColor = Color.WhiteSmoke;
        pnlTopBar.Controls.Add(lblUserSession);
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(805, 42);

        // lblUserSession
        lblUserSession.AutoSize = true;
        lblUserSession.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUserSession.ForeColor = Color.DimGray;
        lblUserSession.Location = new Point(20, 11);
        lblUserSession.Name = "lblUserSession";
        lblUserSession.Size = new Size(210, 21);
        lblUserSession.Text = "Tài khoản: Chưa đăng nhập";

        // lbServerIP
        lbServerIP.AutoSize = true;
        lbServerIP.Location = new Point(20, 60);
        lbServerIP.Name = "lbServerIP";
        lbServerIP.Size = new Size(66, 20);
        lbServerIP.Text = "Server IP";

        // txtServerIP
        txtServerIP.Location = new Point(92, 57);
        txtServerIP.Name = "txtServerIP";
        txtServerIP.Size = new Size(180, 27);
        txtServerIP.TabIndex = 0;
        txtServerIP.Text = "127.0.0.1";

        // lblPort
        lblPort.AutoSize = true;
        lblPort.Location = new Point(290, 60);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(35, 20);
        lblPort.Text = "Port";

        // txtPort
        txtPort.Location = new Point(332, 57);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(90, 27);
        txtPort.TabIndex = 1;
        txtPort.Text = "5000";

        // btnConnect
        btnConnect.BackColor = Color.FromArgb(34, 139, 87);
        btnConnect.FlatAppearance.BorderSize = 0;
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.ForeColor = Color.White;
        btnConnect.Location = new Point(445, 55);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(165, 32);
        btnConnect.TabIndex = 2;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = false;
        btnConnect.Click += btnConnect_Click;

        // btnDisconnect
        btnDisconnect.BackColor = Color.FromArgb(220, 68, 55);
        btnDisconnect.Enabled = false;
        btnDisconnect.FlatAppearance.BorderSize = 0;
        btnDisconnect.FlatStyle = FlatStyle.Flat;
        btnDisconnect.ForeColor = Color.White;
        btnDisconnect.Location = new Point(620, 55);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(165, 32);
        btnDisconnect.TabIndex = 3;
        btnDisconnect.Text = "Disconnect";
        btnDisconnect.UseVisualStyleBackColor = false;
        btnDisconnect.Click += btnDisconnect_Click;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Location = new Point(20, 96);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(115, 20);
        lblStatus.Text = "⬤ Chưa kết nối";

        // lblClientEndpoint
        lblClientEndpoint.AutoSize = true;
        lblClientEndpoint.ForeColor = Color.SteelBlue;
        lblClientEndpoint.Location = new Point(445, 96);
        lblClientEndpoint.Name = "lblClientEndpoint";
        lblClientEndpoint.Size = new Size(184, 20);
        lblClientEndpoint.Text = "Client IP: --- | Client Port: ---";

        // lblCommands
        lblCommands.AutoSize = true;
        lblCommands.Location = new Point(20, 134);
        lblCommands.Name = "lblCommands";
        lblCommands.Size = new Size(162, 20);
        lblCommands.Text = "Danh sách lệnh (30 lệnh)";

        // lstCommands
        lstCommands.FormattingEnabled = true;
        lstCommands.ItemHeight = 20;
        lstCommands.Items.AddRange(new object[]
        {
            "hostname", "whoami", "sysinfo", "ver", "uptime", "env", "pwd",
            "ipconfig", "ipconfig_all", "netstat", "arp", "getmac", "ping", "nslookup", "tracert", "route",
            "tasklist", "ps_count", "kill", "services", "cpu", "ram",
            "dir", "tree", "drives", "mkdir", "rmdir", "type",
            "time", "date"
        });
        lstCommands.Location = new Point(20, 160);
        lstCommands.Name = "lstCommands";
        lstCommands.Size = new Size(230, 344);
        lstCommands.TabIndex = 4;

        // lblArguments
        lblArguments.AutoSize = true;
        lblArguments.Location = new Point(20, 514);
        lblArguments.Name = "lblArguments";
        lblArguments.Size = new Size(146, 20);
        lblArguments.Text = "Tham số (Arguments)";

        // txtArguments
        txtArguments.Location = new Point(20, 540);
        txtArguments.Name = "txtArguments";
        txtArguments.PlaceholderText = "Vd: 8.8.8.8 hoặc PID";
        txtArguments.Size = new Size(230, 27);
        txtArguments.TabIndex = 5;

        // btnSend
        btnSend.BackColor = Color.FromArgb(37, 99, 235);
        btnSend.Enabled = false;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.ForeColor = Color.White;
        btnSend.Location = new Point(20, 578);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(230, 42);
        btnSend.TabIndex = 6;
        btnSend.Text = "Send Command";
        btnSend.UseVisualStyleBackColor = false;
        btnSend.Click += btnSend_Click;

        // lblResult
        lblResult.AutoSize = true;
        lblResult.Location = new Point(270, 134);
        lblResult.Name = "lblResult";
        lblResult.Size = new Size(115, 20);
        lblResult.Text = "Terminal Output";

        // btnClear
        btnClear.Location = new Point(675, 128);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 28);
        btnClear.TabIndex = 8;
        btnClear.Text = "Xóa màn hình";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;

        // txtResult
        txtResult.BackColor = Color.Black;
        txtResult.Font = new Font("Consolas", 10F);
        txtResult.ForeColor = Color.Lime;
        txtResult.Location = new Point(270, 160);
        txtResult.Name = "txtResult";
        txtResult.ReadOnly = true;
        txtResult.Size = new Size(515, 460);
        txtResult.TabIndex = 7;
        txtResult.Text = "";

        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(805, 640);
        Controls.Add(pnlTopBar);
        Controls.Add(txtResult);
        Controls.Add(btnClear);
        Controls.Add(lblResult);
        Controls.Add(btnSend);
        Controls.Add(txtArguments);
        Controls.Add(lblArguments);
        Controls.Add(lstCommands);
        Controls.Add(lblCommands);
        Controls.Add(lblClientEndpoint);
        Controls.Add(lblStatus);
        Controls.Add(btnDisconnect);
        Controls.Add(btnConnect);
        Controls.Add(txtPort);
        Controls.Add(lblPort);
        Controls.Add(txtServerIP);
        Controls.Add(lbServerIP);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Remote Command Client - Trạm điều khiển";
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTopBar;
    private Label lblUserSession;
    private Label lbServerIP;
    private TextBox txtServerIP;
    private Label lblPort;
    private TextBox txtPort;
    private Button btnConnect;
    private Button btnDisconnect;
    private Label lblStatus;
    private Label lblClientEndpoint;
    private Label lblCommands;
    private ListBox lstCommands;
    private Label lblArguments;
    private TextBox txtArguments;
    private Button btnSend;
    private Label lblResult;
    private Button btnClear;
    private RichTextBox txtResult;
}
