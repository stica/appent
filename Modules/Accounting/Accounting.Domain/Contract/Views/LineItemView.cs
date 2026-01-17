namespace Accounting.Domain.Contract.Views
{
    public class LineItemView
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public KontoView Konto { get; set; } = new();
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Vat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal Total { get; set; }
    }
}
