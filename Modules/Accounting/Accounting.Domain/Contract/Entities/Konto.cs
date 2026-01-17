using Dapper.Contrib.Extensions;
using Start.Common.Interfaces;

namespace Accounting.Domain.Contract.Entities
{
    [Table("[accounting].[Konto]")]
    public class Konto : IAuditInfo
    {
        [Key]
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public bool IsFrequentlyUsed { get; set; }

        public int UsageCount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
