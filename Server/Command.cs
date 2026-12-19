using System.Collections;
using System.Diagnostics;
using System.Text;

namespace Server
{
    // Lớp quản lý danh sách 30 lệnh cho phép (whitelist), phân quyền và thực thi lệnh
    public class Command
    {
        private static readonly HashSet<string> SupportedCommands = new HashSet<string>
        {
            // Nhóm Hệ thống (7)
            "hostname", "whoami", "sysinfo", "ver", "uptime", "env", "pwd",
            // Nhóm Mạng (9)
            "ipconfig", "ipconfig_all", "netstat", "arp", "getmac", "ping", "nslookup", "tracert", "route",
            // Nhóm Tiến trình & Dịch vụ (6)
            "tasklist", "ps_count", "kill", "services", "cpu", "ram",
            // Nhóm Tệp & Thư mục (6)
            "dir", "tree", "drives", "mkdir", "rmdir", "type",
            // Nhóm Tiện ích (2)
            "time", "date"
        };

        // Các lệnh thay đổi hệ thống hoặc đọc thông tin nhạy cảm chỉ dành cho Admin
        private static readonly HashSet<string> AdminOnlyCommands = new HashSet<string>
        {
            "kill", "mkdir", "rmdir", "env", "pwd", "type"
        };

        // Kiểm tra lệnh có nằm trong danh sách cho phép hay không
        public static bool IsSupported(string command)
        {
            return !string.IsNullOrWhiteSpace(command) && SupportedCommands.Contains(command);
        }

        // Kiểm tra vai trò (Admin / User) có được phép thực thi lệnh hay không
        public static bool CanExecute(string role, string command)
        {
            if (role == "Admin")
            {
                return true;
            }

            return !AdminOnlyCommands.Contains(command);
        }

        // Thực thi lệnh hợp lệ kèm tham số (nếu có), trả về trạng thái thành công và kết quả
        public static bool Execute(string command, string arguments, out string output)
        {
            string arg = arguments?.Trim() ?? "";

            if (HasDangerousChars(arg))
            {
                output = "Tham số chứa ký tự không hợp lệ!";
                return false;
            }

            try
            {
                switch (command)
                {
                    // --- Nhóm Hệ thống ---
                    case "hostname":
                        output = Environment.MachineName;
                        return true;

                    case "whoami":
                        output = Environment.UserName;
                        return true;

                    case "sysinfo":
                        return RunProcess(GetSystemExe("systeminfo.exe"), Array.Empty<string>(), out output);

                    case "ver":
                        output = Environment.OSVersion.VersionString;
                        return true;

                    case "uptime":
                        TimeSpan up = TimeSpan.FromMilliseconds(Environment.TickCount64);
                        output = $"Thời gian hoạt động: {up.Days} ngày, {up.Hours} giờ, {up.Minutes} phút, {up.Seconds} giây";
                        return true;

                    case "env":
                        StringBuilder envBuilder = new StringBuilder();
                        foreach (DictionaryEntry entry in Environment.GetEnvironmentVariables())
                        {
                            envBuilder.AppendLine($"{entry.Key}={entry.Value}");
                        }
                        output = envBuilder.ToString().TrimEnd();
                        return true;

                    case "pwd":
                        output = AppDomain.CurrentDomain.BaseDirectory;
                        return true;

                    // --- Nhóm Mạng ---
                    case "ipconfig":
                        return RunProcess(GetSystemExe("ipconfig.exe"), Array.Empty<string>(), out output);

                    case "ipconfig_all":
                        return RunProcess(GetSystemExe("ipconfig.exe"), new[] { "/all" }, out output);

                    case "netstat":
                        return RunProcess(GetSystemExe("netstat.exe"), new[] { "-an" }, out output);

                    case "arp":
                        return RunProcess(GetSystemExe("arp.exe"), new[] { "-a" }, out output);

                    case "getmac":
                        return RunProcess(GetSystemExe("getmac.exe"), Array.Empty<string>(), out output);

                    case "ping":
                        if (!IsValidHostOrIp(arg))
                        {
                            output = "Vui lòng nhập IP hoặc tên miền hợp lệ (vd: 8.8.8.8)!";
                            return false;
                        }
                        return RunProcess(GetSystemExe("ping.exe"), new[] { "-n", "4", arg }, out output);

                    case "nslookup":
                        if (!IsValidHostOrIp(arg))
                        {
                            output = "Vui lòng nhập tên miền hoặc IP hợp lệ (vd: google.com)!";
                            return false;
                        }
                        return RunProcess(GetSystemExe("nslookup.exe"), new[] { arg }, out output);

                    case "tracert":
                        if (!IsValidHostOrIp(arg))
                        {
                            output = "Vui lòng nhập IP hoặc tên miền hợp lệ (vd: 8.8.8.8)!";
                            return false;
                        }
                        return RunProcess(GetSystemExe("tracert.exe"), new[] { "-h", "10", arg }, out output);

                    case "route":
                        return RunProcess(GetSystemExe("route.exe"), new[] { "print" }, out output);

                    // --- Nhóm Tiến trình & Dịch vụ ---
                    case "tasklist":
                        Process[] allProcs = Process.GetProcesses();
                        Array.Sort(allProcs, (a, b) => string.Compare(a.ProcessName, b.ProcessName, StringComparison.OrdinalIgnoreCase));
                        StringBuilder taskBuilder = new StringBuilder();
                        int limit = Math.Min(30, allProcs.Length);
                        for (int i = 0; i < limit; i++)
                        {
                            taskBuilder.AppendLine($"{allProcs[i].ProcessName} (PID: {allProcs[i].Id})");
                        }
                        if (allProcs.Length > 30)
                        {
                            taskBuilder.Append($"... (hiển thị 30/{allProcs.Length} tiến trình)");
                        }
                        output = taskBuilder.ToString().TrimEnd();
                        return true;

                    case "ps_count":
                        output = $"Tổng số tiến trình đang chạy: {Process.GetProcesses().Length}";
                        return true;

                    case "kill":
                        if (!int.TryParse(arg, out int pid) || pid <= 0)
                        {
                            output = "Vui lòng nhập PID hợp lệ (số nguyên dương)!";
                            return false;
                        }
                        return RunProcess(GetSystemExe("taskkill.exe"), new[] { "/PID", pid.ToString(), "/F" }, out output);

                    case "services":
                        return RunProcess(GetSystemExe("net.exe"), new[] { "start" }, out output);

                    case "cpu":
                        output = $"Số nhân CPU logic: {Environment.ProcessorCount}\n" +
                                 $"Kiến trúc xử lý: {System.Runtime.InteropServices.RuntimeInformation.OSArchitecture}\n" +
                                 $"Số tiến trình đang chạy: {Process.GetProcesses().Length}";
                        return true;

                    case "ram":
                        var memInfo = GC.GetGCMemoryInfo();
                        long totalMb = memInfo.TotalAvailableMemoryBytes / (1024 * 1024);
                        long procMb = Process.GetCurrentProcess().WorkingSet64 / (1024 * 1024);
                        output = $"RAM khả dụng hệ thống: {totalMb:N0} MB\n" +
                                 $"RAM tiến trình Server đang dùng: {procMb:N0} MB";
                        return true;

                    // --- Nhóm Tệp & Thư mục ---
                    case "dir":
                        string dirPath = string.IsNullOrEmpty(arg) ? AppDomain.CurrentDomain.BaseDirectory : arg;
                        if (!Directory.Exists(dirPath))
                        {
                            output = $"Thư mục không tồn tại: {dirPath}";
                            return false;
                        }
                        string[] entries = Directory.GetFileSystemEntries(dirPath);
                        if (entries.Length == 0)
                        {
                            output = "(Thư mục trống)";
                            return true;
                        }
                        StringBuilder dirBuilder = new StringBuilder();
                        foreach (string entry in entries)
                        {
                            string tag = Directory.Exists(entry) ? "[DIR] " : "[FILE]";
                            dirBuilder.AppendLine($"{tag} {Path.GetFileName(entry)}");
                        }
                        output = dirBuilder.ToString().TrimEnd();
                        return true;

                    case "tree":
                        if (string.IsNullOrEmpty(arg))
                        {
                            return RunProcess(GetSystemExe("cmd.exe"), new[] { "/c", "tree", "/A" }, out output);
                        }
                        if (!Directory.Exists(arg))
                        {
                            output = $"Thư mục không tồn tại: {arg}";
                            return false;
                        }
                        return RunProcess(GetSystemExe("cmd.exe"), new[] { "/c", "tree", arg, "/A" }, out output);

                    case "drives":
                        DriveInfo[] drives = DriveInfo.GetDrives();
                        StringBuilder driveBuilder = new StringBuilder();
                        foreach (DriveInfo d in drives)
                        {
                            if (d.IsReady)
                            {
                                long freeGb = d.AvailableFreeSpace / (1024 * 1024 * 1024);
                                long totalGb = d.TotalSize / (1024 * 1024 * 1024);
                                driveBuilder.AppendLine($"{d.Name} ({d.DriveType}) - Trống {freeGb} GB / {totalGb} GB");
                            }
                            else
                            {
                                driveBuilder.AppendLine($"{d.Name} ({d.DriveType}) - Chưa sẵn sàng");
                            }
                        }
                        output = driveBuilder.ToString().TrimEnd();
                        return true;

                    case "mkdir":
                        if (string.IsNullOrEmpty(arg))
                        {
                            output = "Vui lòng nhập tên hoặc đường dẫn thư mục cần tạo!";
                            return false;
                        }
                        Directory.CreateDirectory(arg);
                        output = $"Đã tạo thư mục: {arg}";
                        return true;

                    case "rmdir":
                        if (string.IsNullOrEmpty(arg))
                        {
                            output = "Vui lòng nhập tên hoặc đường dẫn thư mục rỗng cần xóa!";
                            return false;
                        }
                        if (!Directory.Exists(arg))
                        {
                            output = $"Thư mục không tồn tại: {arg}";
                            return false;
                        }
                        Directory.Delete(arg, false);
                        output = $"Đã xóa thư mục: {arg}";
                        return true;

                    case "type":
                        if (string.IsNullOrEmpty(arg))
                        {
                            output = "Vui lòng nhập đường dẫn tệp cần đọc!";
                            return false;
                        }
                        string fullPath = Path.GetFullPath(arg);
                        if (Path.GetFileName(fullPath).Equals("users.json", StringComparison.OrdinalIgnoreCase))
                        {
                            output = "Không được phép đọc tệp tài khoản users.json!";
                            return false;
                        }
                        if (!File.Exists(fullPath))
                        {
                            output = $"Không tìm thấy tệp: {arg}";
                            return false;
                        }
                        if (new FileInfo(fullPath).Length > 50 * 1024)
                        {
                            output = "Tệp quá lớn (chỉ hỗ trợ đọc tệp tối đa 50 KB)!";
                            return false;
                        }
                        output = File.ReadAllText(fullPath);
                        return true;

                    // --- Nhóm Tiện ích ---
                    case "time":
                        output = DateTime.Now.ToString("HH:mm:ss");
                        return true;

                    case "date":
                        output = DateTime.Now.ToString("dd/MM/yyyy");
                        return true;

                    default:
                        output = "Lệnh không được hỗ trợ!";
                        return false;
                }
            }
            catch (Exception ex)
            {
                output = "Lỗi thực thi lệnh: " + ex.Message;
                return false;
            }
        }

        // Lấy đường dẫn đầy đủ tới tệp thực thi trong thư mục System32
        private static string GetSystemExe(string exeName)
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), exeName);
        }

        // Chặn các ký tự có thể gây chèn lệnh hoặc mở rộng biến môi trường
        private static bool HasDangerousChars(string input)
        {
            char[] dangerous = { '&', '|', ';', '>', '<', '^', '%', '\r', '\n', '"' };
            return input.IndexOfAny(dangerous) >= 0;
        }

        // Kiểm tra tham số IP hoặc tên miền hợp lệ (chặn cờ lệnh bắt đầu bằng '-' hoặc '/')
        private static bool IsValidHostOrIp(string input)
        {
            if (string.IsNullOrEmpty(input) || input.StartsWith('-') || input.StartsWith('/'))
            {
                return false;
            }

            foreach (char c in input)
            {
                bool valid = char.IsLetterOrDigit(c) || c == '.' || c == '-' || c == ':';
                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        // Chạy tiến trình với ArgumentList an toàn, đọc luồng song song để tránh deadlock và Kill nếu quá giờ
        private static bool RunProcess(string fileName, string[] args, out string output)
        {
            ProcessStartInfo info = new ProcessStartInfo
            {
                FileName = fileName,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            foreach (string a in args)
            {
                info.ArgumentList.Add(a);
            }

            using (Process? process = Process.Start(info))
            {
                if (process == null)
                {
                    output = "Không thể khởi chạy tiến trình!";
                    return false;
                }

                // Đọc song song StandardOutput và StandardError trước WaitForExit để tránh deadlock
                Task<string> outTask = process.StandardOutput.ReadToEndAsync();
                Task<string> errTask = process.StandardError.ReadToEndAsync();

                bool exited = process.WaitForExit(15000);
                if (!exited)
                {
                    try { process.Kill(true); } catch { }
                    output = "Lệnh thực thi vượt quá thời gian cho phép (15 giây)!";
                    return false;
                }

                string stdout = outTask.GetAwaiter().GetResult();
                string stderr = errTask.GetAwaiter().GetResult();

                if (process.ExitCode != 0 && !string.IsNullOrWhiteSpace(stderr))
                {
                    output = stderr.Trim();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(stdout) && !string.IsNullOrWhiteSpace(stderr))
                {
                    output = stderr.Trim();
                    return process.ExitCode == 0;
                }

                output = string.IsNullOrWhiteSpace(stdout) ? "(Không có dữ liệu trả về)" : stdout.TrimEnd();
                return process.ExitCode == 0;
            }
        }
    }
}
