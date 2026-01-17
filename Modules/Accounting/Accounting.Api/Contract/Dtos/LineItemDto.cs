namespace Accounting.Api.Contract.Requests
{
    public class LineItemDto
    {
        public string KontoCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Vat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal Total { get; set; }
    }
}
