namespace Server;

// Form đăng nhập (hoặc khởi tạo lần đầu) tài khoản Admin trước khi mở Bảng giám sát Server
public partial class FormAdminLogin : Form
{
    private readonly Authentication auth;
    private readonly bool isFirstSetup;

    // Tên tài khoản Admin đã đăng nhập thành công để hiển thị trên Form1
    public string LoggedInUsername { get; private set; } = "";

    // Khởi tạo Form và tự động chọn chế độ Đăng nhập hoặc Tạo Admin đầu tiên
    public FormAdminLogin()
    {
        InitializeComponent();
        auth = new Authentication();
        isFirstSetup = !auth.HasAdminAccount();

        if (isFirstSetup)
        {
            lblHeader.Text = "KHỞI TẠO TÀI KHOẢN ADMIN";
            btnLogin.Text = "Tạo Admin & Vào hệ thống";
            lblStatus.Text = "Trạng thái: Chưa có tài khoản Admin, hãy tạo mới.";
        }
    }

    // Xử lý đăng nhập hoặc khởi tạo tài khoản Admin đầu tiên
    private void btnLogin_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowStatusError("Trạng thái: Vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!");
            return;
        }

        if (isFirstSetup)
        {
            if (auth.CreateFirstAdmin(username, password, out string setupMessage))
            {
                LoggedInUsername = username;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowStatusError("Trạng thái: " + setupMessage);
            }
            return;
        }

        UserAccount? account = auth.LoginAdminLocal(username, password, out string loginMessage);
        if (account != null)
        {
            LoggedInUsername = account.Username;
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            ShowStatusError("Trạng thái: " + loginMessage);
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }

    // Thoát ứng dụng Server
    private void btnExit_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // Hiển thị thông báo lỗi ngay trên dòng Trạng thái phía dưới
    private void ShowStatusError(string message)
    {
        lblStatus.ForeColor = Color.Crimson;
        lblStatus.Text = message;
    }
}
