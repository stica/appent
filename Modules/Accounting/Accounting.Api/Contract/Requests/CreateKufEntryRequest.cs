namespace Accounting.Api.Contract.Requests
{
    public class CreateKufEntryRequest
    {
        public int InvoiceId { get; set; }
        public DateTime EntryDate { get; set; }
        public string? Notes { get; set; }
    }
}
