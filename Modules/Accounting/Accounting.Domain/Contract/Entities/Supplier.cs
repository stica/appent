using Dapper.Contrib.Extensions;
using Start.Common.Interfaces;

namespace Accounting.Domain.Contract.Entities
{
    [Table("[accounting].[Supplier]")]
    public class Supplier : IAuditInfo
    {
        [Key]
        public int Id { get; set; }

        public string JibPib { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
