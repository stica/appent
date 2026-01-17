using Accounting.Domain.Contract.Enums;
using Dapper.Contrib.Extensions;
using Start.Common.Interfaces;

namespace Accounting.Domain.Contract.Entities
{
    [Table("[accounting].[User]")]
    public class User : IAuditInfo
    {
        [Key]
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;

        public string JibPib { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
