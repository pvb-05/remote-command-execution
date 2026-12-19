using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Server
{
    // Thông tin một tài khoản lưu trong users.json
    public class UserAccount
    {
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "User"; // "Admin" hoặc "User"
        public bool IsLocked { get; set; } = false;
    }

    // Dữ liệu hiển thị trên bảng quản lý tài khoản (không chứa PasswordHash)
    public class UserSummary
    {
        public string Username { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsLocked { get; set; }
    }

    // Lớp quản lý tài khoản trong users.json, băm SHA-256 và chống dò mật khẩu / spam đăng ký
    public class Authentication
    {
        private const int MaxFailedAttempts = 3;
        private const int MaxRegisterAttempts = 5;
        private const int LockSeconds = 30;

        private readonly string filePath;
        private readonly object usersLock = new object();
        private readonly List<UserAccount> users = new List<UserAccount>();

        private readonly Dictionary<string, int> failedLoginCount = new Dictionary<string, int>();
        private readonly Dictionary<string, DateTime> loginLockedUntil = new Dictionary<string, DateTime>();

        private readonly Dictionary<string, int> registerCount = new Dictionary<string, int>();
        private readonly Dictionary<string, DateTime> registerLockedUntil = new Dictionary<string, DateTime>();

        // Nạp danh sách tài khoản từ users.json (dùng cho Server và FormAdminLogin)
        public Authentication()
        {
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");
            LoadUsers();
        }

        // Nạp danh sách tài khoản từ users.json và đồng bộ tài khoản Admin khởi động Server
        public Authentication(string adminUsername, string adminPassword) : this()
        {
            EnsureAdminAccount(adminUsername, adminPassword);
        }

        // Kiểm tra trong users.json đã có tài khoản Admin nào chưa
        public bool HasAdminAccount()
        {
            lock (usersLock)
            {
                foreach (UserAccount u in users)
                {
                    if (u.Role == "Admin")
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        // Khởi tạo tài khoản Admin đầu tiên khi users.json chưa có Admin
        public bool CreateFirstAdmin(string inputUsername, string inputPassword, out string message)
        {
            string username = inputUsername?.Trim() ?? "";

            if (string.IsNullOrEmpty(username) || username.Contains(' '))
            {
                message = "Username không được rỗng hoặc chứa khoảng trắng!";
                return false;
            }

            if (!IsStrongPassword(inputPassword, out message))
            {
                return false;
            }

            lock (usersLock)
            {
                if (FindUser(username) != null)
                {
                    message = "Username đã tồn tại, vui lòng chọn tên khác!";
                    return false;
                }

                users.Add(new UserAccount
                {
                    Username = username,
                    PasswordHash = HashPassword(inputPassword),
                    Role = "Admin",
                    IsLocked = false
                });

                SaveUsers();
            }

            message = "Khởi tạo tài khoản Admin thành công!";
            return true;
        }

        // Xác thực đăng nhập cho FormAdminLogin (chỉ cho phép Role == Admin)
        public UserAccount? LoginAdminLocal(string inputUsername, string inputPassword, out string message)
        {
            UserAccount? account = Login("LOCAL_ADMIN", inputUsername, inputPassword, out message, out _);
            if (account == null)
            {
                return null;
            }

            if (account.Role != "Admin")
            {
                message = "Tài khoản này không có quyền Quản trị viên (Admin)!";
                return null;
            }

            return account;
        }

        // Kiểm tra đăng nhập theo IP + Username, kiểm tra khóa Admin và khóa tạm 30 giây nếu sai 3 lần
        public UserAccount? Login(
            string clientIp,
            string inputUsername,
            string inputPassword,
            out string message,
            out bool shouldDisconnect)
        {
            string username = inputUsername?.Trim() ?? "";
            string lockKey = clientIp + "|" + username.ToLower();
            string inputHash = HashPassword(inputPassword);

            lock (usersLock)
            {
                if (IsLockedOut(loginLockedUntil, failedLoginCount, lockKey, out int secondsLeft))
                {
                    message = $"Tài khoản đang tạm khóa do nhập sai nhiều lần. Vui lòng thử lại sau {secondsLeft} giây!";
                    shouldDisconnect = true;
                    return null;
                }

                UserAccount? found = FindUser(username);
                if (found != null && found.PasswordHash == inputHash)
                {
                    if (found.IsLocked)
                    {
                        message = "Tài khoản đã bị Admin khóa!";
                        shouldDisconnect = true;
                        return null;
                    }

                    failedLoginCount.Remove(lockKey);
                    loginLockedUntil.Remove(lockKey);
                    message = $"Đăng nhập thành công ({found.Role})";
                    shouldDisconnect = false;
                    return found;
                }

                failedLoginCount.TryGetValue(lockKey, out int currentFail);
                currentFail++;
                failedLoginCount[lockKey] = currentFail;

                if (currentFail >= MaxFailedAttempts)
                {
                    loginLockedUntil[lockKey] = DateTime.Now.AddSeconds(LockSeconds);
                    failedLoginCount.Remove(lockKey);
                    message = $"Sai tài khoản hoặc mật khẩu quá {MaxFailedAttempts} lần. Tạm khóa {LockSeconds} giây và ngắt kết nối!";
                    shouldDisconnect = true;
                    return null;
                }

                int remaining = MaxFailedAttempts - currentFail;
                message = $"Sai tài khoản hoặc mật khẩu (còn {remaining} lần thử)";
                shouldDisconnect = false;
                return null;
            }
        }

        // Đăng ký tài khoản mới quyền User, giới hạn số lần gọi theo IP trong 30 giây
        public bool Register(string clientIp, string inputUsername, string inputPassword, out string message)
        {
            string username = inputUsername?.Trim() ?? "";

            lock (usersLock)
            {
                if (IsLockedOut(registerLockedUntil, registerCount, clientIp, out int secondsLeft))
                {
                    message = $"Bạn thao tác đăng ký quá nhiều lần. Vui lòng thử lại sau {secondsLeft} giây!";
                    return false;
                }

                registerCount.TryGetValue(clientIp, out int count);
                count++;
                registerCount[clientIp] = count;

                if (count > MaxRegisterAttempts)
                {
                    registerLockedUntil[clientIp] = DateTime.Now.AddSeconds(LockSeconds);
                    registerCount.Remove(clientIp);
                    message = $"Vượt quá giới hạn đăng ký. Vui lòng thử lại sau {LockSeconds} giây!";
                    return false;
                }

                if (string.IsNullOrEmpty(username) || username.Contains(' '))
                {
                    message = "Username không được rỗng hoặc chứa khoảng trắng!";
                    return false;
                }

                if (!IsStrongPassword(inputPassword, out message))
                {
                    return false;
                }

                if (FindUser(username) != null)
                {
                    message = "Username đã tồn tại, vui lòng chọn tên khác!";
                    return false;
                }

                users.Add(new UserAccount
                {
                    Username = username,
                    PasswordHash = HashPassword(inputPassword),
                    Role = "User",
                    IsLocked = false
                });

                SaveUsers();
            }

            message = "Đăng ký thành công (quyền User)! Hãy bấm Đăng nhập.";
            return true;
        }

        // Lấy danh sách tài khoản phục vụ hiển thị trên giao diện (không trả về PasswordHash)
        public List<UserSummary> GetAllUsers()
        {
            List<UserSummary> result = new List<UserSummary>();
            lock (usersLock)
            {
                foreach (UserAccount u in users)
                {
                    result.Add(new UserSummary
                    {
                        Username = u.Username,
                        Role = u.Role,
                        IsLocked = u.IsLocked
                    });
                }
            }
            return result;
        }

        // Khóa hoặc mở khóa một tài khoản (chặn tự khóa chính Admin đang đăng nhập)
        public bool SetUserLocked(string username, bool isLocked, string currentAdmin, out string message)
        {
            string target = username?.Trim() ?? "";
            if (target.Equals(currentAdmin, StringComparison.OrdinalIgnoreCase))
            {
                message = "Không thể tự khóa hoặc mở khóa tài khoản Admin đang đăng nhập!";
                return false;
            }

            lock (usersLock)
            {
                UserAccount? user = FindUser(target);
                if (user == null)
                {
                    message = $"Không tìm thấy tài khoản '{target}'!";
                    return false;
                }

                user.IsLocked = isLocked;
                SaveUsers();
            }

            message = isLocked
                ? $"Đã khóa tài khoản '{target}'."
                : $"Đã mở khóa tài khoản '{target}'.";
            return true;
        }

        // Xóa một tài khoản khỏi hệ thống (chặn tự xóa chính Admin đang đăng nhập)
        public bool DeleteUser(string username, string currentAdmin, out string message)
        {
            string target = username?.Trim() ?? "";
            if (target.Equals(currentAdmin, StringComparison.OrdinalIgnoreCase))
            {
                message = "Không thể tự xóa tài khoản Admin đang đăng nhập!";
                return false;
            }

            lock (usersLock)
            {
                UserAccount? user = FindUser(target);
                if (user == null)
                {
                    message = $"Không tìm thấy tài khoản '{target}'!";
                    return false;
                }

                users.Remove(user);
                SaveUsers();
            }

            message = $"Đã xóa tài khoản '{target}'.";
            return true;
        }

        // Xóa toàn bộ bộ đếm khóa tạm khi Server dừng hoặc khởi động lại
        public void ClearRateLimits()
        {
            lock (usersLock)
            {
                failedLoginCount.Clear();
                loginLockedUntil.Clear();
                registerCount.Clear();
                registerLockedUntil.Clear();
            }
        }

        // Kiểm tra mật khẩu mạnh: tối thiểu 9 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt
        public static bool IsStrongPassword(string password, out string errorMessage)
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

        // Băm mật khẩu sang chuỗi hex SHA-256
        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        // Kiểm tra khóa tạm theo key và tự dọn trạng thái khi đã hết hạn
        private static bool IsLockedOut(
            Dictionary<string, DateTime> lockMap,
            Dictionary<string, int> countMap,
            string key,
            out int secondsLeft)
        {
            if (lockMap.TryGetValue(key, out DateTime unlockTime))
            {
                if (DateTime.Now < unlockTime)
                {
                    secondsLeft = (int)Math.Ceiling((unlockTime - DateTime.Now).TotalSeconds);
                    return true;
                }

                lockMap.Remove(key);
                countMap.Remove(key);
            }

            secondsLeft = 0;
            return false;
        }

        // Tìm tài khoản theo Username (không phân biệt hoa thường)
        private UserAccount? FindUser(string username)
        {
            foreach (UserAccount u in users)
            {
                if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    return u;
                }
            }
            return null;
        }

        // Đọc danh sách tài khoản từ tệp users.json nếu đã tồn tại
        private void LoadUsers()
        {
            lock (usersLock)
            {
                if (!File.Exists(filePath)) return;

                try
                {
                    string json = File.ReadAllText(filePath);
                    List<UserAccount>? loaded = JsonSerializer.Deserialize<List<UserAccount>>(json);
                    if (loaded != null)
                    {
                        users.Clear();
                        users.AddRange(loaded);
                    }
                }
                catch
                {
                    users.Clear();
                }
            }
        }

        // Đồng bộ duy nhất 1 tài khoản Admin cấu hình từ giao diện Server (giữ nguyên các tài khoản User)
        private void EnsureAdminAccount(string adminUsername, string adminPassword)
        {
            string cleanUsername = adminUsername?.Trim() ?? "";
            if (string.IsNullOrEmpty(cleanUsername) || string.IsNullOrEmpty(adminPassword)) return;

            lock (usersLock)
            {
                for (int i = users.Count - 1; i >= 0; i--)
                {
                    if (users[i].Role == "Admin" &&
                        !users[i].Username.Equals(cleanUsername, StringComparison.OrdinalIgnoreCase))
                    {
                        users.RemoveAt(i);
                    }
                }

                UserAccount? existing = FindUser(cleanUsername);
                if (existing != null)
                {
                    existing.Username = cleanUsername;
                    existing.PasswordHash = HashPassword(adminPassword);
                    existing.Role = "Admin";
                    existing.IsLocked = false;
                }
                else
                {
                    users.Add(new UserAccount
                    {
                        Username = cleanUsername,
                        PasswordHash = HashPassword(adminPassword),
                        Role = "Admin",
                        IsLocked = false
                    });
                }

                SaveUsers();
            }
        }

        // Lưu danh sách tài khoản ra tệp users.json
        private void SaveUsers()
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(users, options));
        }
    }
}
