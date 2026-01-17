using Accounting.Domain.Contract.Enums;

namespace Accounting.Domain.Contract.Commands
{
    public class CreateInvoiceCommand
    {
        public int UserId { get; set; }
        public string? UploadId { get; set; }

        // Supplier
        public string SupplierJibPib { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierAddress { get; set; } = string.Empty;
        public string SupplierCity { get; set; } = string.Empty;
        public string SupplierCountry { get; set; } = string.Empty;

        // Customer
        public string CustomerJibPib { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string CustomerCity { get; set; } = string.Empty;
        public string CustomerCountry { get; set; } = string.Empty;

        // Dates
        public DateTime IssueDate { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? DueDate { get; set; }

        // Totals
        public decimal Subtotal { get; set; }
        public decimal VatTotal { get; set; }
        public decimal Total { get; set; }

        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

        public List<LineItemCommand> LineItems { get; set; } = new();
    }

    public class LineItemCommand
    {
        public string KontoCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Vat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal Total { get; set; }
    }
}
