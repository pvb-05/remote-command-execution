using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace Server
{
    public class Command
    {
        private static readonly HashSet<string> SupportedCommands = new HashSet<string>
        {
            "hostname", "dir", "ipconfig", "whoami", "sysinfo", "tasklist", "time"
        };

        public static bool IsSupported(string command)
        {
            return !string.IsNullOrWhiteSpace(command) && SupportedCommands.Contains(command);
        }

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