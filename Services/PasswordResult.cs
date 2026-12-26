namespace Services
{
    public class PasswordResult
    {
        public bool IsValid { get; set; }
        public int Score { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
