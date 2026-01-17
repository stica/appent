using Accounting.Api.Contract.Requests;

namespace Accounting.Api.Contract.Responses
{
    public class InvoiceResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UploadId { get; set; }
        public SupplierDto Supplier { get; set; } = new();
        public CustomerDto Customer { get; set; } = new();
        public InvoiceDatesDto Dates { get; set; } = new();
        public List<LineItemResponse> LineItems { get; set; } = new();
        public InvoiceTotalsDto Totals { get; set; } = new();
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class LineItemResponse
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public KontoDto Konto { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Vat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal Total { get; set; }
    }
}
