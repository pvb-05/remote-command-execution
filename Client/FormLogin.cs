using Message = Shared.Message;

namespace Client;

// Form đăng nhập / đăng ký hiển thị sau khi Server chấp nhận kết nối
public partial class FormLogin : Form
{
    private readonly TCPClient client;

    // Lưu tên tài khoản và vai trò sau khi đăng nhập thành công
    public string LoggedInUsername { get; private set; } = "";
    public string LoggedInRole { get; private set; } = "";

    // Khởi tạo Form với đối tượng TCPClient đang mở kết nối
    public FormLogin(TCPClient client)
    {
        InitializeComponent();
        this.client = client;
    }

    // Gửi thông tin Username/Password lên Server để xác thực đăng nhập
    private void btnLogin_Click(object sender, EventArgs e)
    {
        if (!TryGetCredentials("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", out string username, out string password))
        {
            return;
        }

        try
        {
            Message response = client.Login(username, password);

            if (response.Success)
            {
                LoggedInUsername = username;
                LoggedInRole = response.Output.Contains("(Admin)") ? "Admin" : "User";
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            ShowStatus(response.Output, isError: true);
            txtPassword.Clear();
            txtPassword.Focus();

            // Nếu Server đã đóng kết nối do sai quá 3 lần thì đóng FormLogin
            if (!client.IsConnected)
            {
                MessageBox.Show(response.Output);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi đăng nhập: " + ex.Message);
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    // Gửi yêu cầu tạo tài khoản mới (quyền User) lưu vào users.json trên Server
    private void btnRegister_Click(object sender, EventArgs e)
    {
        if (!TryGetCredentials("Vui lòng nhập tài khoản và mật khẩu muốn đăng ký!", out string username, out string password))
        {
            return;
        }

        if (!IsStrongPassword(password, out string passError))
        {
            ShowStatus(passError, isError: true);
            return;
        }

        try
        {
            Message response = client.Register(username, password);
            ShowStatus(response.Output, isError: !response.Success);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi đăng ký: " + ex.Message);
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    // Hủy và đóng Form
    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // Kiểm tra và lấy cặp tài khoản/mật khẩu từ ô nhập
    private bool TryGetCredentials(string emptyMessage, out string username, out string password)
    {
        username = txtUsername.Text.Trim();
        password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ShowStatus(emptyMessage, isError: true);
            return false;
        }

        return true;
    }

    // Kiểm tra mật khẩu mạnh: tối thiểu 9 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt
    private static bool IsStrongPassword(string password, out string errorMessage)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 9)
        {
            errorMessage = "Mật khẩu phải có ít nhất 9 ký tự!";
            return false;
        }

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSpecial = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
            else if (!char.IsWhiteSpace(c)) hasSpecial = true;
        }

        if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
        {
            errorMessage = "Mật khẩu phải gồm ít nhất 1 chữ hoa, 1 chữ thường, 1 chữ số và 1 ký tự đặc biệt!";
            return false;
        }

        errorMessage = "";
        return true;
    }

    // Hiển thị thông báo lỗi hoặc thành công lên nhãn trạng thái của Form
    private void ShowStatus(string message, bool isError)
    {
        lblError.ForeColor = isError ? Color.Crimson : Color.SeaGreen;
        lblError.Text = message;
    }
}
