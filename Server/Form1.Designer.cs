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
        pnlConfigBar = new Panel();
        lbServerIP = new Label();
        txtServerIP = new TextBox();
        lblPort = new Label();
        txtPort = new TextBox();
        btnStart = new Button();
        btnStop = new Button();
        lblStatus = new Label();
        tabMain = new TabControl();
        tabMonitor = new TabPage();
        lblPending = new Label();
        lstPendingClients = new ListBox();
        btnApprove = new Button();
        btnReject = new Button();
        lblConnected = new Label();
        lstConnectedClients = new ListBox();
        btnDisconnectClient = new Button();
        lblLogs = new Label();
        txtLogs = new RichTextBox();
        tabUsers = new TabPage();
        lblUsersCount = new Label();
        btnRefreshUsers = new Button();
        btnLockUser = new Button();
        btnUnlockUser = new Button();
        btnDeleteUser = new Button();
        dgvUsers = new DataGridView();
        colUsername = new DataGridViewTextBoxColumn();
        colRole = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        pnlTopBar.SuspendLayout();
        pnlConfigBar.SuspendLayout();
        tabMain.SuspendLayout();
        tabMonitor.SuspendLayout();
        tabUsers.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
        SuspendLayout();

        // pnlTopBar
        pnlTopBar.BackColor = Color.FromArgb(20, 49, 81);
        pnlTopBar.Controls.Add(btnLogout);
        pnlTopBar.Controls.Add(lblAdminSession);
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Size = new Size(860, 56);

        // lblAdminSession
        lblAdminSession.AutoSize = true;
        lblAdminSession.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAdminSession.ForeColor = Color.FromArgb(186, 230, 253);
        lblAdminSession.Location = new Point(16, 18);
        lblAdminSession.Name = "lblAdminSession";
        lblAdminSession.Size = new Size(320, 21);
        lblAdminSession.Text = "Tài khoản: admin (Quản trị viên) | Đã xác thực";

        // btnLogout
        btnLogout.BackColor = Color.FromArgb(29, 108, 163);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(742, 13);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(102, 30);
        btnLogout.TabIndex = 0;
        btnLogout.Text = "Đăng xuất";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;

        // pnlConfigBar
        pnlConfigBar.BackColor = Color.FromArgb(240, 245, 249);
        pnlConfigBar.Controls.Add(lblStatus);
        pnlConfigBar.Controls.Add(btnStop);
        pnlConfigBar.Controls.Add(btnStart);
        pnlConfigBar.Controls.Add(txtPort);
        pnlConfigBar.Controls.Add(lblPort);
        pnlConfigBar.Controls.Add(txtServerIP);
        pnlConfigBar.Controls.Add(lbServerIP);
        pnlConfigBar.Location = new Point(0, 56);
        pnlConfigBar.Name = "pnlConfigBar";
        pnlConfigBar.Size = new Size(860, 50);

        // lbServerIP
        lbServerIP.AutoSize = true;
        lbServerIP.Font = new Font("Segoe UI", 9F);
        lbServerIP.ForeColor = Color.FromArgb(30, 41, 59);
        lbServerIP.Location = new Point(16, 15);
        lbServerIP.Name = "lbServerIP";
        lbServerIP.Size = new Size(60, 20);
        lbServerIP.Text = "IP Server";

        // txtServerIP
        txtServerIP.BackColor = Color.White;
        txtServerIP.BorderStyle = BorderStyle.FixedSingle;
        txtServerIP.Font = new Font("Segoe UI", 9.5F);
        txtServerIP.ForeColor = Color.FromArgb(15, 23, 42);
        txtServerIP.Location = new Point(84, 12);
        txtServerIP.Name = "txtServerIP";
        txtServerIP.Size = new Size(140, 29);
        txtServerIP.TabIndex = 1;
        txtServerIP.Text = "127.0.0.1";

        // lblPort
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 9F);
        lblPort.ForeColor = Color.FromArgb(30, 41, 59);
        lblPort.Location = new Point(236, 15);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(31, 20);
        lblPort.Text = "Port";

        // txtPort
        txtPort.BackColor = Color.White;
        txtPort.BorderStyle = BorderStyle.FixedSingle;
        txtPort.Font = new Font("Segoe UI", 9.5F);
        txtPort.ForeColor = Color.FromArgb(15, 23, 42);
        txtPort.Location = new Point(272, 12);
        txtPort.Name = "txtPort";
        txtPort.Size = new Size(76, 29);
        txtPort.TabIndex = 2;
        txtPort.Text = "5000";

        // btnStart
        btnStart.BackColor = Color.FromArgb(29, 108, 163);
        btnStart.Cursor = Cursors.Hand;
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(362, 11);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(104, 29);
        btnStart.TabIndex = 3;
        btnStart.Text = "Start Server";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;

        // btnStop
        btnStop.BackColor = Color.FromArgb(203, 213, 225);
        btnStop.Cursor = Cursors.Hand;
        btnStop.Enabled = false;
        btnStop.FlatAppearance.BorderSize = 0;
        btnStop.FlatStyle = FlatStyle.Flat;
        btnStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnStop.ForeColor = Color.FromArgb(100, 116, 139);
        btnStop.Location = new Point(474, 11);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(104, 29);
        btnStop.TabIndex = 4;
        btnStop.Text = "Stop Server";
        btnStop.UseVisualStyleBackColor = false;
        btnStop.Click += btnStop_Click;

        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Location = new Point(592, 15);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(176, 20);
        lblStatus.Text = "⬤ Server chưa hoạt động";

        // tabMain
        tabMain.Controls.Add(tabMonitor);
        tabMain.Controls.Add(tabUsers);
        tabMain.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        tabMain.Location = new Point(12, 114);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(836, 520);
        tabMain.TabIndex = 5;

        // tabMonitor
        tabMonitor.BackColor = Color.White;
        tabMonitor.Controls.Add(txtLogs);
        tabMonitor.Controls.Add(lblLogs);
        tabMonitor.Controls.Add(btnDisconnectClient);
        tabMonitor.Controls.Add(lstConnectedClients);
        tabMonitor.Controls.Add(lblConnected);
        tabMonitor.Controls.Add(btnReject);
        tabMonitor.Controls.Add(btnApprove);
        tabMonitor.Controls.Add(lstPendingClients);
        tabMonitor.Controls.Add(lblPending);
        tabMonitor.Name = "tabMonitor";
        tabMonitor.Padding = new Padding(6);
        tabMonitor.Text = "BẢNG GIÁM SÁT";

        // lblPending
        lblPending.AutoSize = true;
        lblPending.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPending.ForeColor = Color.FromArgb(15, 23, 42);
        lblPending.Location = new Point(12, 14);
        lblPending.Name = "lblPending";
        lblPending.Text = "CHỜ DUYỆT KẾT NỐI (0)";

        // lstPendingClients
        lstPendingClients.BackColor = Color.White;
        lstPendingClients.BorderStyle = BorderStyle.FixedSingle;
        lstPendingClients.Font = new Font("Segoe UI", 9.5F);
        lstPendingClients.ForeColor = Color.FromArgb(15, 23, 42);
        lstPendingClients.FormattingEnabled = true;
        lstPendingClients.ItemHeight = 21;
        lstPendingClients.Location = new Point(12, 38);
        lstPendingClients.Name = "lstPendingClients";
        lstPendingClients.Size = new Size(392, 180);
        lstPendingClients.TabIndex = 0;

        // btnApprove
        btnApprove.BackColor = Color.FromArgb(29, 108, 163);
        btnApprove.Cursor = Cursors.Hand;
        btnApprove.FlatAppearance.BorderSize = 0;
        btnApprove.FlatStyle = FlatStyle.Flat;
        btnApprove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnApprove.ForeColor = Color.White;
        btnApprove.Location = new Point(12, 224);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(110, 30);
        btnApprove.TabIndex = 1;
        btnApprove.Text = "Chấp nhận";
        btnApprove.UseVisualStyleBackColor = false;
        btnApprove.Click += btnApprove_Click;

        // btnReject
        btnReject.BackColor = Color.FromArgb(29, 108, 163);
        btnReject.Cursor = Cursors.Hand;
        btnReject.FlatAppearance.BorderSize = 0;
        btnReject.FlatStyle = FlatStyle.Flat;
        btnReject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnReject.ForeColor = Color.White;
        btnReject.Location = new Point(130, 224);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(110, 30);
        btnReject.TabIndex = 2;
        btnReject.Text = "Từ chối";
        btnReject.UseVisualStyleBackColor = false;
        btnReject.Click += btnReject_Click;

        // lblConnected
        lblConnected.AutoSize = true;
        lblConnected.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblConnected.ForeColor = Color.FromArgb(15, 23, 42);
        lblConnected.Location = new Point(422, 14);
        lblConnected.Name = "lblConnected";
        lblConnected.Text = "CLIENT ONLINE (0)";

        // lstConnectedClients
        lstConnectedClients.BackColor = Color.White;
        lstConnectedClients.BorderStyle = BorderStyle.FixedSingle;
        lstConnectedClients.Font = new Font("Segoe UI", 9.5F);
        lstConnectedClients.ForeColor = Color.FromArgb(15, 23, 42);
        lstConnectedClients.FormattingEnabled = true;
        lstConnectedClients.ItemHeight = 21;
        lstConnectedClients.Location = new Point(422, 38);
        lstConnectedClients.Name = "lstConnectedClients";
        lstConnectedClients.Size = new Size(392, 180);
        lstConnectedClients.TabIndex = 3;

        // btnDisconnectClient
        btnDisconnectClient.BackColor = Color.FromArgb(29, 108, 163);
        btnDisconnectClient.Cursor = Cursors.Hand;
        btnDisconnectClient.FlatAppearance.BorderSize = 0;
        btnDisconnectClient.FlatStyle = FlatStyle.Flat;
        btnDisconnectClient.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDisconnectClient.ForeColor = Color.White;
        btnDisconnectClient.Location = new Point(422, 224);
        btnDisconnectClient.Name = "btnDisconnectClient";
        btnDisconnectClient.Size = new Size(120, 30);
        btnDisconnectClient.TabIndex = 4;
        btnDisconnectClient.Text = "Ngắt kết nối";
        btnDisconnectClient.UseVisualStyleBackColor = false;
        btnDisconnectClient.Click += btnDisconnectClient_Click;

        // lblLogs
        lblLogs.AutoSize = true;
        lblLogs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblLogs.ForeColor = Color.FromArgb(15, 23, 42);
        lblLogs.Location = new Point(12, 268);
        lblLogs.Name = "lblLogs";
        lblLogs.Text = "SERVER LOGS";

        // txtLogs
        txtLogs.BackColor = Color.White;
        txtLogs.BorderStyle = BorderStyle.FixedSingle;
        txtLogs.Font = new Font("Consolas", 9.5F);
        txtLogs.ForeColor = Color.FromArgb(30, 41, 59);
        txtLogs.Location = new Point(12, 292);
        txtLogs.Name = "txtLogs";
        txtLogs.ReadOnly = true;
        txtLogs.Size = new Size(802, 188);
        txtLogs.TabIndex = 5;
        txtLogs.Text = "";

        // tabUsers
        tabUsers.BackColor = Color.White;
        tabUsers.Controls.Add(dgvUsers);
        tabUsers.Controls.Add(btnDeleteUser);
        tabUsers.Controls.Add(btnUnlockUser);
        tabUsers.Controls.Add(btnLockUser);
        tabUsers.Controls.Add(btnRefreshUsers);
        tabUsers.Controls.Add(lblUsersCount);
        tabUsers.Name = "tabUsers";
        tabUsers.Padding = new Padding(6);
        tabUsers.Text = "QUẢN TRỊ SERVER";

        // lblUsersCount
        lblUsersCount.AutoSize = true;
        lblUsersCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUsersCount.ForeColor = Color.FromArgb(15, 23, 42);
        lblUsersCount.Location = new Point(12, 18);
        lblUsersCount.Name = "lblUsersCount";
        lblUsersCount.Text = "DANH SÁCH TÀI KHOẢN (0)";

        // btnRefreshUsers
        btnRefreshUsers.BackColor = Color.FromArgb(29, 108, 163);
        btnRefreshUsers.Cursor = Cursors.Hand;
        btnRefreshUsers.FlatAppearance.BorderSize = 0;
        btnRefreshUsers.FlatStyle = FlatStyle.Flat;
        btnRefreshUsers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnRefreshUsers.ForeColor = Color.White;
        btnRefreshUsers.Location = new Point(342, 12);
        btnRefreshUsers.Name = "btnRefreshUsers";
        btnRefreshUsers.Size = new Size(92, 30);
        btnRefreshUsers.TabIndex = 0;
        btnRefreshUsers.Text = "Làm mới";
        btnRefreshUsers.UseVisualStyleBackColor = false;
        btnRefreshUsers.Click += btnRefreshUsers_Click;

        // btnLockUser
        btnLockUser.BackColor = Color.FromArgb(29, 108, 163);
        btnLockUser.Cursor = Cursors.Hand;
        btnLockUser.FlatAppearance.BorderSize = 0;
        btnLockUser.FlatStyle = FlatStyle.Flat;
        btnLockUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLockUser.ForeColor = Color.White;
        btnLockUser.Location = new Point(442, 12);
        btnLockUser.Name = "btnLockUser";
        btnLockUser.Size = new Size(124, 30);
        btnLockUser.TabIndex = 1;
        btnLockUser.Text = "Khóa tài khoản";
        btnLockUser.UseVisualStyleBackColor = false;
        btnLockUser.Click += btnLockUser_Click;

        // btnUnlockUser
        btnUnlockUser.BackColor = Color.FromArgb(29, 108, 163);
        btnUnlockUser.Cursor = Cursors.Hand;
        btnUnlockUser.FlatAppearance.BorderSize = 0;
        btnUnlockUser.FlatStyle = FlatStyle.Flat;
        btnUnlockUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnUnlockUser.ForeColor = Color.White;
        btnUnlockUser.Location = new Point(574, 12);
        btnUnlockUser.Name = "btnUnlockUser";
        btnUnlockUser.Size = new Size(116, 30);
        btnUnlockUser.TabIndex = 2;
        btnUnlockUser.Text = "Mở tài khoản";
        btnUnlockUser.UseVisualStyleBackColor = false;
        btnUnlockUser.Click += btnUnlockUser_Click;

        // btnDeleteUser
        btnDeleteUser.BackColor = Color.FromArgb(29, 108, 163);
        btnDeleteUser.Cursor = Cursors.Hand;
        btnDeleteUser.FlatAppearance.BorderSize = 0;
        btnDeleteUser.FlatStyle = FlatStyle.Flat;
        btnDeleteUser.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDeleteUser.ForeColor = Color.White;
        btnDeleteUser.Location = new Point(698, 12);
        btnDeleteUser.Name = "btnDeleteUser";
        btnDeleteUser.Size = new Size(116, 30);
        btnDeleteUser.TabIndex = 3;
        btnDeleteUser.Text = "Xóa tài khoản";
        btnDeleteUser.UseVisualStyleBackColor = false;
        btnDeleteUser.Click += btnDeleteUser_Click;

        // dgvUsers
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false;
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUsers.BackgroundColor = Color.White;
        dgvUsers.BorderStyle = BorderStyle.FixedSingle;
        dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 249);
        dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUsername, colRole, colStatus });
        dgvUsers.DefaultCellStyle.BackColor = Color.White;
        dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
        dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 108, 163);
        dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;
        dgvUsers.EnableHeadersVisualStyles = false;
        dgvUsers.Location = new Point(12, 50);
        dgvUsers.MultiSelect = false;
        dgvUsers.Name = "dgvUsers";
        dgvUsers.ReadOnly = true;
        dgvUsers.RowHeadersVisible = false;
        dgvUsers.RowTemplate.Height = 26;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.Size = new Size(802, 430);
        dgvUsers.TabIndex = 3;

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

        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(860, 646);
        Controls.Add(tabMain);
        Controls.Add(pnlConfigBar);
        Controls.Add(pnlTopBar);
        ForeColor = Color.FromArgb(15, 23, 42);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Remote Command Server | Bảng giám sát & Quản trị";
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        pnlConfigBar.ResumeLayout(false);
        pnlConfigBar.PerformLayout();
        tabMain.ResumeLayout(false);
        tabMonitor.ResumeLayout(false);
        tabMonitor.PerformLayout();
        tabUsers.ResumeLayout(false);
        tabUsers.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlTopBar;
    private Label lblAdminSession;
    private Button btnLogout;
    private Panel pnlConfigBar;
    private Label lbServerIP;
    private TextBox txtServerIP;
    private Label lblPort;
    private TextBox txtPort;
    private Button btnStart;
    private Button btnStop;
    private Label lblStatus;
    private TabControl tabMain;
    private TabPage tabMonitor;
    private Label lblPending;
    private ListBox lstPendingClients;
    private Button btnApprove;
    private Button btnReject;
    private Label lblConnected;
    private ListBox lstConnectedClients;
    private Button btnDisconnectClient;
    private Label lblLogs;
    private RichTextBox txtLogs;
    private TabPage tabUsers;
    private Label lblUsersCount;
    private Button btnRefreshUsers;
    private Button btnLockUser;
    private Button btnUnlockUser;
    private Button btnDeleteUser;
    private DataGridView dgvUsers;
    private DataGridViewTextBoxColumn colUsername;
    private DataGridViewTextBoxColumn colRole;
    private DataGridViewTextBoxColumn colStatus;
}
