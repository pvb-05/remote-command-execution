using System.Diagnostics;

namespace Server
{
    // Lớp quản lý danh sách lệnh cho phép (whitelist) và thực thi lệnh
    public class Command
    {
        private static readonly HashSet<string> SupportedCommands = new HashSet<string>
        {
            "hostname", "dir", "ipconfig", "whoami", "sysinfo", "tasklist", "time"
        };

        // Kiểm tra lệnh có nằm trong danh sách cho phép hay không
        public static bool IsSupported(string command)
        {
            return !string.IsNullOrWhiteSpace(command) && SupportedCommands.Contains(command);
        }

        // Thực thi lệnh hợp lệ và trả về kết quả dạng chuỗi
        public static string Execute(string command)
        {
            switch (command)
            {
                case "hostname":
                    return Environment.MachineName;

                case "whoami":
                    return Environment.UserName;

                case "time":
                    return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                case "sysinfo":
                    TimeSpan uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
                    return $"OS: {Environment.OSVersion}\n" +
                           $"64-bit OS: {Environment.Is64BitOperatingSystem}\n" +
                           $"CPU Cores: {Environment.ProcessorCount}\n" +
                           $"Uptime: {uptime.Days}d {uptime.Hours}h {uptime.Minutes}m";

                case "tasklist":
                    var processes = Process.GetProcesses()
                        .OrderBy(p => p.ProcessName)
                        .Take(30) // Giới hạn 30 tiến trình đầu cho gọn màn hình
                        .Select(p => $"{p.ProcessName} (PID: {p.Id})");
                    return string.Join("\n", processes);

                case "dir":
                    string path = AppDomain.CurrentDomain.BaseDirectory;
                    string[] files = Directory.GetFileSystemEntries(path);
                    return string.Join("\n", files.Select(Path.GetFileName));

                case "ipconfig":
                    // Gọi tiến trình ipconfig.exe và đọc luồng xuất chuẩn
                    ProcessStartInfo info = new ProcessStartInfo
                    {
                        FileName = Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.System),
                            "ipconfig.exe"),
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    };

                    using (Process process = Process.Start(info)!)
                    {
                        string result = process.StandardOutput.ReadToEnd();
                        process.WaitForExit(5000);
                        return result;
                    }

                default:
                    return "Lệnh không được hỗ trợ!";
            }
        }
    }
}
