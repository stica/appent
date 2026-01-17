using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Views;

namespace Accounting.Domain.Managers
{
    public interface IKufManager
    {
        Task<int> CreateKufEntryAsync(CreateKufEntryCommand command);
        Task<List<KufEntryView>> GetKufEntriesByInvoiceIdAsync(int invoiceId);
    }
}
