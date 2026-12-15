namespace Server
{
    // Lớp kiểm tra thông tin đăng nhập của Client
    public class Authentication
    {
        private string username;
        private string password;

        // Khởi tạo tài khoản hợp lệ từ cấu hình Server
        public Authentication(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        // Đối chiếu Username và Password Client gửi lên
        public bool Login(string inputUsername, string inputPassword)
        {
            return inputUsername == username && inputPassword == password;
        }
    }
}
