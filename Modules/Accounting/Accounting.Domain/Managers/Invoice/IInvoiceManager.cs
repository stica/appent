using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Views;

namespace Accounting.Domain.Managers
{
    public interface IInvoiceManager
    {
        Task<int> CreateInvoiceAsync(CreateInvoiceCommand command);
        Task UpdateInvoiceAsync(UpdateInvoiceCommand command);
        Task DeleteInvoiceAsync(int invoiceId);
        Task<InvoiceView?> GetInvoiceByIdAsync(int invoiceId);
        Task<(List<InvoiceView> Items, int Total)> GetInvoicesAsync(int userId, int page, int size, string? status = null);
        Task<string> UploadInvoiceImageAsync(int userId, string base64Image);
        Task<InvoiceView?> ParseUploadedInvoiceAsync(string uploadId);
        Task<InvoiceView> UploadAndParseInvoiceAsync(int userId, string base64Image);
    }
}
