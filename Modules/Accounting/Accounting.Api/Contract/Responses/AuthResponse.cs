namespace Accounting.Api.Contract.Responses
{
    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public UserResponse User { get; set; } = new();
        public int ExpiresIn { get; set; }
    }
}
