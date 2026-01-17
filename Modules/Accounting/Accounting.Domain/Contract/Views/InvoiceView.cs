using Accounting.Domain.Contract.Enums;

namespace Accounting.Domain.Contract.Views
{
    public class InvoiceView
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UploadId { get; set; }
        public SupplierView Supplier { get; set; } = new();
        public CustomerView Customer { get; set; } = new();
        public InvoiceDatesView Dates { get; set; } = new();
        public List<LineItemView> LineItems { get; set; } = new();
        public InvoiceTotalsView Totals { get; set; } = new();
        public InvoiceStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class InvoiceDatesView
    {
        public DateTime IssueDate { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class InvoiceTotalsView
    {
        public decimal Subtotal { get; set; }
        public decimal VatTotal { get; set; }
        public decimal Total { get; set; }
    }

    public class CustomerView
    {
        public string JibPib { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
