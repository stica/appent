using Accounting.Domain.Contract.Enums;
using Dapper.Contrib.Extensions;
using Start.Common.Interfaces;

namespace Accounting.Domain.Contract.Entities
{
    [Table("[accounting].[KufEntry]")]
    public class KufEntry : IAuditInfo
    {
        [Key]
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        public int UserId { get; set; }

        public DateTime EntryDate { get; set; }

        public KufEntryStatus Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
