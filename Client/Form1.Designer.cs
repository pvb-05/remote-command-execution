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
        pnlConfigBar = new Panel();
        lblStatus = new Label();
        btnDisconnect = new Button();
        btnConnect = new Button();
        txtPort = new TextBox();
        lblPort = new Label();
        txtServerIP = new TextBox();
        lbServerIP = new Label();
        lblClientEndpoint = new Label();
        lblCommands = new Label();
        lstCommands = new ListBox();
        lblCommandInput = new Label();
        txtCommand = new TextBox();
        lblArguments = new Label();
        txtArguments = new TextBox();
        btnSend = new Button();
        lblResult = new Label();
        btnClear = new Button();
        txtResult = new RichTextBox();
        pnlTopBar.SuspendLayout();
        pnlConfigBar.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTopBar
        // 
        pnlTopBar.BackColor = Color.FromArgb(20, 49, 81);
        pnlTopBar.Controls.Add(lblUserSession);
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(840, 54);
        pnlTopBar.TabIndex = 1;
        // 
        // lblUserSession
        // 
        lblUserSession.AutoSize = true;
        lblUserSession.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUserSession.ForeColor = Color.FromArgb(186, 230, 253);
        lblUserSession.Location = new Point(16, 18);
        lblUserSession.Name = "lblUserSession";
        lblUserSession.Size = new Size(218, 21);
        lblUserSession.TabIndex = 0;
        lblUserSession.Text = "Tài khoản: Chưa đăng nhập";
        // 
        // pnlConfigBar
        // 
        pnlConfigBar.BackColor = Color.FromArgb(240, 245, 249);
        pnlConfigBar.Controls.Add(lblStatus);
        pnlConfigBar.Controls.Add(btnDisconnect);
        pnlConfigBar.Controls.Add(btnConnect);
        pnlConfigBar.Controls.Add(txtPort);
        pnlConfigBar.Controls.Add(lblPort);
        pnlConfigBar.Controls.Add(txtServerIP);
        pnlConfigBar.Controls.Add(lbServerIP);
        pnlConfigBar.Location = new Point(0, 54);
        pnlConfigBar.Name = "pnlConfigBar";
        pnlConfigBar.Size = new Size(840, 48);
        pnlConfigBar.TabIndex = 0;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(592, 14);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(115, 20);
        lblStatus.TabIndex = 0;
        lblStatus.Text = "⬤ Chưa kết nối";
        // 
        // btnDisconnect
        // 
        btnDisconnect.BackColor = Color.FromArgb(203, 213, 225);
        btnDisconnect.Cursor = Cursors.Hand;
        btnDisconnect.Enabled = false;
        btnDisconnect.FlatAppearance.BorderSize = 0;
        btnDisconnect.FlatStyle = FlatStyle.Flat;
        btnDisconnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDisconnect.ForeColor = Color.FromArgb(100, 116, 139);
        btnDisconnect.Location = new Point(474, 10);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(104, 29);
        btnDisconnect.TabIndex = 3;
        btnDisconnect.Text = "Disconnect";
        btnDisconnect.UseVisualStyleBackColor = false;
        btnDisconnect.Click += btnDisconnect_Click;
        // 
        // btnConnect
        // 
        btnConnect.BackColor = Color.FromArgb(29, 108, 163);
        btnConnect.Cursor = Cursors.Hand;
        btnConnect.FlatAppearance.BorderSize = 0;
        btnConnect.FlatStyle = FlatStyle.Flat;
        btnConnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnConnect.ForeColor = Color.White;
        btnConnect.Location = new Point(362, 10);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(104, 29);
        btnConnect.TabIndex = 2;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = false;
        btnConnect.Click += btnConnect_Click;
        // 
        // txtPort
        // 
        txtPort.BackColor = Color.White;
        txtPort.BorderStyle = BorderStyle.FixedSingle;
        txtPort.Font = new Font("Segoe UI", 9.5F);
        txtPort.ForeColor = Color.FromArgb(15, 23, 42);
        txtPort.Location = new Point(272, 11);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(76, 29);
        txtPort.TabIndex = 1;
        txtPort.Text = "5000";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 9F);
        lblPort.ForeColor = Color.FromArgb(30, 41, 59);
        lblPort.Location = new Point(236, 14);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(35, 20);
        lblPort.TabIndex = 4;
        lblPort.Text = "Port";
        // 
        // txtServerIP
        // 
        txtServerIP.BackColor = Color.White;
        txtServerIP.BorderStyle = BorderStyle.FixedSingle;
        txtServerIP.Font = new Font("Segoe UI", 9.5F);
        txtServerIP.ForeColor = Color.FromArgb(15, 23, 42);
        txtServerIP.Location = new Point(84, 11);
        txtServerIP.Name = "txtServerIP";
        txtServerIP.Size = new Size(140, 29);
        txtServerIP.TabIndex = 0;
        txtServerIP.Text = "127.0.0.1";
        // 
        // lbServerIP
        // 
        lbServerIP.AutoSize = true;
        lbServerIP.Font = new Font("Segoe UI", 9F);
        lbServerIP.ForeColor = Color.FromArgb(30, 41, 59);
        lbServerIP.Location = new Point(16, 14);
        lbServerIP.Name = "lbServerIP";
        lbServerIP.Size = new Size(66, 20);
        lbServerIP.TabIndex = 5;
        lbServerIP.Text = "IP Server";
        // 
        // lblClientEndpoint
        // 
        lblClientEndpoint.AutoSize = true;
        lblClientEndpoint.Font = new Font("Segoe UI", 9F);
        lblClientEndpoint.ForeColor = Color.FromArgb(29, 108, 163);
        lblClientEndpoint.Location = new Point(268, 110);
        lblClientEndpoint.Name = "lblClientEndpoint";
        lblClientEndpoint.Size = new Size(193, 20);
        lblClientEndpoint.TabIndex = 13;
        lblClientEndpoint.Text = "Client IP: --- | Client Port: ---";
        // 
        // lblCommands
        // 
        lblCommands.AutoSize = true;
        lblCommands.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCommands.ForeColor = Color.FromArgb(15, 23, 42);
        lblCommands.Location = new Point(16, 114);
        lblCommands.Name = "lblCommands";
        lblCommands.Size = new Size(174, 20);
        lblCommands.TabIndex = 12;
        lblCommands.Text = "DANH SÁCH LỆNH (30)";
        // 
        // lstCommands
        // 
        lstCommands.BackColor = Color.White;
        lstCommands.BorderStyle = BorderStyle.FixedSingle;
        lstCommands.Font = new Font("Segoe UI", 9.5F);
        lstCommands.ForeColor = Color.FromArgb(15, 23, 42);
        lstCommands.FormattingEnabled = true;
        lstCommands.Items.AddRange(new object[] { "hostname", "whoami", "sysinfo", "ver", "uptime", "env", "pwd", "ipconfig", "ipconfig_all", "netstat", "arp", "getmac", "ping", "nslookup", "tracert", "route", "tasklist", "ps_count", "kill", "services", "cpu", "ram", "dir", "tree", "drives", "mkdir", "rmdir", "type", "time", "date" });
        lstCommands.Location = new Point(16, 138);
        lstCommands.Name = "lstCommands";
        lstCommands.Size = new Size(236, 275);
        lstCommands.TabIndex = 4;
        lstCommands.SelectedIndexChanged += lstCommands_SelectedIndexChanged;
        // 
        // lblCommandInput
        // 
        lblCommandInput.AutoSize = true;
        lblCommandInput.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCommandInput.ForeColor = Color.FromArgb(15, 23, 42);
        lblCommandInput.Location = new Point(16, 444);
        lblCommandInput.Name = "lblCommandInput";
        lblCommandInput.Size = new Size(126, 20);
        lblCommandInput.TabIndex = 11;
        lblCommandInput.Text = "LỆNH THỰC THI ";
        // 
        // txtCommand
        // 
        txtCommand.BackColor = Color.White;
        txtCommand.BorderStyle = BorderStyle.FixedSingle;
        txtCommand.Font = new Font("Segoe UI", 9.5F);
        txtCommand.ForeColor = Color.FromArgb(15, 23, 42);
        txtCommand.Location = new Point(16, 468);
        txtCommand.Name = "txtCommand";
        txtCommand.PlaceholderText = "Chọn hoặc gõ tên lệnh...";
        txtCommand.Size = new Size(236, 29);
        txtCommand.TabIndex = 5;
        // 
        // lblArguments
        // 
        lblArguments.AutoSize = true;
        lblArguments.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblArguments.ForeColor = Color.FromArgb(15, 23, 42);
        lblArguments.Location = new Point(16, 510);
        lblArguments.Name = "lblArguments";
        lblArguments.Size = new Size(169, 20);
        lblArguments.TabIndex = 10;
        lblArguments.Text = "THAM SỐ (TÙY CHỌN)";
        // 
        // txtArguments
        // 
        txtArguments.BackColor = Color.White;
        txtArguments.BorderStyle = BorderStyle.FixedSingle;
        txtArguments.Font = new Font("Segoe UI", 9.5F);
        txtArguments.ForeColor = Color.FromArgb(15, 23, 42);
        txtArguments.Location = new Point(16, 534);
        txtArguments.Name = "txtArguments";
        txtArguments.PlaceholderText = "Vd: 8.8.8.8 hoặc PID";
        txtArguments.Size = new Size(236, 29);
        txtArguments.TabIndex = 6;
        // 
        // btnSend
        // 
        btnSend.BackColor = Color.FromArgb(203, 213, 225);
        btnSend.Cursor = Cursors.Hand;
        btnSend.Enabled = false;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSend.ForeColor = Color.FromArgb(100, 116, 139);
        btnSend.Location = new Point(16, 574);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(236, 40);
        btnSend.TabIndex = 7;
        btnSend.Text = "Send Command";
        btnSend.UseVisualStyleBackColor = false;
        btnSend.Click += btnSend_Click;
        // 
        // lblResult
        // 
        lblResult.AutoSize = true;
        lblResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblResult.ForeColor = Color.FromArgb(15, 23, 42);
        lblResult.Location = new Point(268, 136);
        lblResult.Name = "lblResult";
        lblResult.Size = new Size(150, 20);
        lblResult.TabIndex = 9;
        lblResult.Text = "TERMINAL OUTPUT";
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(29, 108, 163);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(712, 129);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(112, 27);
        btnClear.TabIndex = 8;
        btnClear.Text = "Xóa màn hình";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // txtResult
        // 
        txtResult.BackColor = Color.FromArgb(15, 23, 42);
        txtResult.BorderStyle = BorderStyle.FixedSingle;
        txtResult.Font = new Font("Consolas", 10F);
        txtResult.ForeColor = Color.FromArgb(134, 239, 172);
        txtResult.Location = new Point(268, 160);
        txtResult.Name = "txtResult";
        txtResult.ReadOnly = true;
        txtResult.Size = new Size(556, 454);
        txtResult.TabIndex = 7;
        txtResult.Text = "";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(840, 632);
        Controls.Add(pnlConfigBar);
        Controls.Add(pnlTopBar);
        Controls.Add(txtResult);
        Controls.Add(btnClear);
        Controls.Add(lblResult);
        Controls.Add(btnSend);
        Controls.Add(txtArguments);
        Controls.Add(lblArguments);
        Controls.Add(txtCommand);
        Controls.Add(lblCommandInput);
        Controls.Add(lstCommands);
        Controls.Add(lblCommands);
        Controls.Add(lblClientEndpoint);
        ForeColor = Color.FromArgb(15, 23, 42);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Remote Command Client | Trạm điều khiển";
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        pnlConfigBar.ResumeLayout(false);
        pnlConfigBar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTopBar;
    private Label lblUserSession;
    private Panel pnlConfigBar;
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
    private Label lblCommandInput;
    private TextBox txtCommand;
    private Label lblArguments;
    private TextBox txtArguments;
    private Button btnSend;
    private Label lblResult;
    private Button btnClear;
    private RichTextBox txtResult;
}
