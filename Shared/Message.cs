namespace Shared
{
    // Cấu trúc thông điệp JSON dùng chung giữa Client và Server
    public class Message
    {
        public string Type { get; set; } = "";       // CONNECT_ACCEPTED, CONNECT_REJECTED, LOGIN, LOGIN_RESULT, COMMAND, RESULT
        public string Command { get; set; } = "";    // Tên lệnh chính (vd: "ping")
        public string Arguments { get; set; } = "";  // Tham số đi kèm (vd: "8.8.8.8")
        public bool Success { get; set; }
        public string Output { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
