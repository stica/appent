using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Views;

namespace Accounting.Domain.Managers
{
    public interface ISupplierManager
    {
        Task<SupplierView?> GetSupplierByJibAsync(string jibPib);
        Task<int> CreateSupplierAsync(CreateSupplierCommand command);
        Task<List<SupplierView>> GetAllSuppliersAsync();
    }
}
