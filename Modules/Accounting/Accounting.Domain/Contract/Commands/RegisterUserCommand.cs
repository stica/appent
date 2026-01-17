namespace Accounting.Domain.Contract.Commands
{
    public class RegisterUserCommand
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string JibPib { get; set; } = string.Empty;
    }
}
