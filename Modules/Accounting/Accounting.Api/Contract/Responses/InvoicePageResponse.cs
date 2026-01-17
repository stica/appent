namespace Accounting.Api.Contract.Responses
{
    public class InvoicePageResponse
    {
        public List<InvoiceResponse> Items { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int Size { get; set; }
    }
}
