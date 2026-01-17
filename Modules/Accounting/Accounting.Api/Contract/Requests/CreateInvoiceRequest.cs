namespace Accounting.Api.Contract.Requests
{
    public class CreateInvoiceRequest
    {
        public string? UploadId { get; set; }
        public SupplierDto Supplier { get; set; } = new();
        public CustomerDto Customer { get; set; } = new();
        public InvoiceDatesDto Dates { get; set; } = new();
        public List<LineItemDto> LineItems { get; set; } = new();
        public InvoiceTotalsDto Totals { get; set; } = new();
        public string Status { get; set; } = "Draft";
    }
}
