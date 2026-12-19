namespace Server;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yêu cầu đăng nhập Admin trước khi mở Bảng giám sát; hỗ trợ Đăng xuất quay lại
        while (true)
        {
            using FormAdminLogin loginForm = new FormAdminLogin();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using Form1 mainForm = new Form1(loginForm.LoggedInUsername);
            Application.Run(mainForm);

            if (!mainForm.LogoutRequested)
            {
                break;
            }
        }
    }
}
