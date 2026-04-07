using Accounting.Domain.Contract.Enums;
using Dapper.Contrib.Extensions;
using Start.Common.Interfaces;

namespace Accounting.Domain.Contract.Entities
{
    [Table("[accounting].[Invoice]")]
    public class Invoice : IAuditInfo, ICompanyScoped
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public int CompanyId { get; set; }

        public string? UploadId { get; set; }

        // Supplier Information
        public int? SupplierId { get; set; }
        public string SupplierJibPib { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string SupplierAddress { get; set; } = string.Empty;
        public string SupplierCity { get; set; } = string.Empty;
        public string SupplierCountry { get; set; } = string.Empty;

        // Customer Information
        public string CustomerJibPib { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string CustomerCity { get; set; } = string.Empty;
        public string CustomerCountry { get; set; } = string.Empty;

        // Invoice Dates
        public DateTime IssueDate { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? DueDate { get; set; }

        // Totals
        public decimal Subtotal { get; set; }
        public decimal VatTotal { get; set; }
        public decimal Total { get; set; }

        public InvoiceStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
