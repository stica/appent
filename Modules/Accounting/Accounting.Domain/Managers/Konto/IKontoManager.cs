using Accounting.Domain.Contract.Views;

namespace Accounting.Domain.Managers
{
    public interface IKontoManager
    {
        Task<List<KontoView>> GetAllKontosAsync();
        Task<List<KontoView>> SearchKontosAsync(string query);
        Task<KontoView?> GetKontoByCodeAsync(string code);
        Task<List<KontoView>> GetMostUsedKontosAsync(int limit = 10);
    }
}
