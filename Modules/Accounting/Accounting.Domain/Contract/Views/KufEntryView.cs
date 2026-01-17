using Accounting.Domain.Contract.Enums;

namespace Accounting.Domain.Contract.Views
{
    public class KufEntryView
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public DateTime EntryDate { get; set; }
        public KufEntryStatus Status { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
