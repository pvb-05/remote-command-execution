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
        tabControlBottom = new TabControl();
        tabLogs = new TabPage();
        txtLogs = new RichTextBox();
        tabUsers = new TabPage();
        dgvUsers = new DataGridView();
        colUsername = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        btnRefreshUsers = new Button();
        btnLockUser = new Button();
        btnUnlockUser = new Button();
        btnDeleteUser = new Button();
        pnlTopBar.SuspendLayout();
        tabControlBottom.SuspendLayout();
        tabLogs.SuspendLayout();
        tabUsers.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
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

        // tabControlBottom
        tabControlBottom.Controls.Add(tabLogs);
        tabControlBottom.Controls.Add(tabUsers);
        tabControlBottom.Location = new Point(20, 412);
        tabControlBottom.Name = "tabControlBottom";
        tabControlBottom.SelectedIndex = 0;
        tabControlBottom.Size = new Size(760, 212);
        tabControlBottom.TabIndex = 10;
        tabControlBottom.SelectedIndexChanged += tabControlBottom_SelectedIndexChanged;

        // tabLogs
        tabLogs.Controls.Add(txtLogs);
        tabLogs.Location = new Point(4, 29);
        tabLogs.Name = "tabLogs";
        tabLogs.Padding = new Padding(4);
        tabLogs.Size = new Size(752, 179);
        tabLogs.TabIndex = 0;
        tabLogs.Text = "Server Logs";
        tabLogs.UseVisualStyleBackColor = true;

        // txtLogs
        txtLogs.BackColor = SystemColors.Window;
        txtLogs.Dock = DockStyle.Fill;
        txtLogs.ForeColor = Color.DimGray;
        txtLogs.Location = new Point(4, 4);
        txtLogs.Name = "txtLogs";
        txtLogs.ReadOnly = true;
        txtLogs.Size = new Size(744, 171);
        txtLogs.TabIndex = 0;
        txtLogs.Text = "";

        // tabUsers
        tabUsers.Controls.Add(btnDeleteUser);
        tabUsers.Controls.Add(btnUnlockUser);
        tabUsers.Controls.Add(btnLockUser);
        tabUsers.Controls.Add(btnRefreshUsers);
        tabUsers.Controls.Add(dgvUsers);
        tabUsers.Location = new Point(4, 29);
        tabUsers.Name = "tabUsers";
        tabUsers.Padding = new Padding(4);
        tabUsers.Size = new Size(752, 179);
        tabUsers.TabIndex = 1;
        tabUsers.Text = "Quản lý tài khoản";
        tabUsers.UseVisualStyleBackColor = true;

        // dgvUsers
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false;
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUsers.BackgroundColor = SystemColors.Window;
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUsername, colRole, colStatus });
        dgvUsers.Location = new Point(8, 8);
        dgvUsers.MultiSelect = false;
        dgvUsers.Name = "dgvUsers";
        dgvUsers.ReadOnly = true;
        dgvUsers.RowHeadersVisible = false;
        dgvUsers.RowTemplate.Height = 26;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.Size = new Size(624, 162);
        dgvUsers.TabIndex = 0;

        // colUsername
        colUsername.HeaderText = "Username";
        colUsername.Name = "colUsername";
        colUsername.ReadOnly = true;

        // colRole
        colRole.HeaderText = "Role";
        colRole.Name = "colRole";
        colRole.ReadOnly = true;

        // colStatus
        colStatus.HeaderText = "Trạng thái";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;

        // btnRefreshUsers
        btnRefreshUsers.BackColor = Color.FromArgb(37, 99, 235);
        btnRefreshUsers.FlatAppearance.BorderSize = 0;
        btnRefreshUsers.FlatStyle = FlatStyle.Flat;
        btnRefreshUsers.ForeColor = Color.White;
        btnRefreshUsers.Location = new Point(640, 8);
        btnRefreshUsers.Name = "btnRefreshUsers";
        btnRefreshUsers.Size = new Size(104, 34);
        btnRefreshUsers.TabIndex = 1;
        btnRefreshUsers.Text = "Làm mới";
        btnRefreshUsers.UseVisualStyleBackColor = false;
        btnRefreshUsers.Click += btnRefreshUsers_Click;

        // btnLockUser
        btnLockUser.BackColor = Color.FromArgb(220, 68, 55);
        btnLockUser.FlatAppearance.BorderSize = 0;
        btnLockUser.FlatStyle = FlatStyle.Flat;
        btnLockUser.ForeColor = Color.White;
        btnLockUser.Location = new Point(640, 50);
        btnLockUser.Name = "btnLockUser";
        btnLockUser.Size = new Size(104, 34);
        btnLockUser.TabIndex = 2;
        btnLockUser.Text = "Khóa TK";
        btnLockUser.UseVisualStyleBackColor = false;
        btnLockUser.Click += btnLockUser_Click;

        // btnUnlockUser
        btnUnlockUser.BackColor = Color.FromArgb(34, 139, 87);
        btnUnlockUser.FlatAppearance.BorderSize = 0;
        btnUnlockUser.FlatStyle = FlatStyle.Flat;
        btnUnlockUser.ForeColor = Color.White;
        btnUnlockUser.Location = new Point(640, 92);
        btnUnlockUser.Name = "btnUnlockUser";
        btnUnlockUser.Size = new Size(104, 34);
        btnUnlockUser.TabIndex = 3;
        btnUnlockUser.Text = "Mở TK";
        btnUnlockUser.UseVisualStyleBackColor = false;
        btnUnlockUser.Click += btnUnlockUser_Click;

        // btnDeleteUser
        btnDeleteUser.BackColor = Color.FromArgb(185, 28, 28);
        btnDeleteUser.FlatAppearance.BorderSize = 0;
        btnDeleteUser.FlatStyle = FlatStyle.Flat;
        btnDeleteUser.ForeColor = Color.White;
        btnDeleteUser.Location = new Point(640, 134);
        btnDeleteUser.Name = "btnDeleteUser";
        btnDeleteUser.Size = new Size(104, 34);
        btnDeleteUser.TabIndex = 4;
        btnDeleteUser.Text = "Xóa TK";
        btnDeleteUser.UseVisualStyleBackColor = false;
        btnDeleteUser.Click += btnDeleteUser_Click;

        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 640);
        Controls.Add(pnlTopBar);
        Controls.Add(tabControlBottom);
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
        tabControlBottom.ResumeLayout(false);
        tabLogs.ResumeLayout(false);
        tabUsers.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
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
    private TabControl tabControlBottom;
    private TabPage tabLogs;
    private RichTextBox txtLogs;
    private TabPage tabUsers;
    private DataGridView dgvUsers;
    private DataGridViewTextBoxColumn colUsername;
    private DataGridViewTextBoxColumn colRole;
    private DataGridViewTextBoxColumn colStatus;
    private Button btnRefreshUsers;
    private Button btnLockUser;
    private Button btnUnlockUser;
    private Button btnDeleteUser;
}
