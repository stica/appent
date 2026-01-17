using Dapper.Contrib.Extensions;
using Start.Common.Interfaces;

namespace Accounting.Domain.Contract.Entities
{
    [Table("[accounting].[LineItem]")]
    public class LineItem : IAuditInfo
    {
        [Key]
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        public int? KontoId { get; set; }
        public string KontoCode { get; set; } = string.Empty;
        public string KontoName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public decimal Vat { get; set; } // Percentage

        public decimal VatAmount { get; set; }

        public decimal Total { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
