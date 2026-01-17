namespace Accounting.Api.Contract.Responses
{
    public class KufEntryResponse
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public DateTime EntryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
