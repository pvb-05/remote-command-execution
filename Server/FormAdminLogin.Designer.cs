namespace Server;

partial class FormAdminLogin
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
        lblHeader = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblNote = new Label();
        btnLogin = new Button();
        btnExit = new Button();
        lblStatus = new Label();
        SuspendLayout();
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHeader.ForeColor = Color.FromArgb(30, 64, 175);
        lblHeader.Location = new Point(24, 18);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(244, 28);
        lblHeader.TabIndex = 7;
        lblHeader.Text = "ĐĂNG NHẬP HỆ THỐNG";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(24, 62);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(187, 20);
        lblUsername.TabIndex = 6;
        lblUsername.Text = "Tên đăng nhập (Username)";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(24, 86);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(370, 27);
        txtUsername.TabIndex = 0;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(24, 124);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(145, 20);
        lblPassword.TabIndex = 5;
        lblPassword.Text = "Mật khẩu (Password)";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(24, 148);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(370, 27);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblNote
        // 
        lblNote.AutoSize = true;
        lblNote.ForeColor = Color.DimGray;
        lblNote.Location = new Point(24, 184);
        lblNote.MaximumSize = new Size(370, 0);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(359, 40);
        lblNote.TabIndex = 4;
        lblNote.Text = "Mật khẩu phải có ít nhất 9 ký tự, có chữ hoa, thường, số, ký tự đặc biệt.";
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(24, 237);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(180, 36);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnExit
        // 
        btnExit.DialogResult = DialogResult.Cancel;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Location = new Point(214, 237);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(180, 36);
        btnExit.TabIndex = 3;
        btnExit.Text = "Thoát";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += btnExit_Click;
        // 
        // lblStatus
        // 
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Location = new Point(24, 294);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(370, 44);
        lblStatus.TabIndex = 0;
        lblStatus.Text = "Trạng thái: Sẵn sàng đăng nhập";
        // 
        // FormAdminLogin
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnExit;
        ClientSize = new Size(420, 352);
        Controls.Add(lblStatus);
        Controls.Add(btnExit);
        Controls.Add(btnLogin);
        Controls.Add(lblNote);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormAdminLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Remote Command Server - Đăng nhập Admin";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblHeader;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblNote;
    private Button btnLogin;
    private Button btnExit;
    private Label lblStatus;
}
