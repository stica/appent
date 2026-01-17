namespace Accounting.Api.Contract.Requests
{
    public class InvoiceTotalsDto
    {
        public decimal Subtotal { get; set; }
        public decimal VatTotal { get; set; }
        public decimal Total { get; set; }
    }
}
