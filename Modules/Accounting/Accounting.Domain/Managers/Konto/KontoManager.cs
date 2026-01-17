using Accounting.Domain.Contract.Entities;
using Accounting.Domain.Contract.Views;
using Start;
using Start.Common.Classes;
using Start.Infrastructure;
using Start.Infrastructure.Entites;

namespace Accounting.Domain.Managers
{
    public class KontoManager : BaseManager, IKontoManager
    {
        public KontoManager(CustomConfigurationProvider appSettings) : base(appSettings)
        {
        }

        public async Task<List<KontoView>> GetAllKontosAsync()
        {
            return await ExecuteWithResultAsync<List<KontoView>>(async (ctx) =>
            {
                var query = "SELECT * FROM [accounting].[Konto] ORDER BY Code";
                var kontos = await ctx.QueryAsync<Contract.Entities.Konto>(query);

                return kontos.Select(k => new KontoView
                {
                    Id = k.Id,
                    Code = k.Code,
                    Name = k.Name,
                    Category = k.Category,
                    IsFrequentlyUsed = k.IsFrequentlyUsed,
                    UsageCount = k.UsageCount
                }).ToList();
            }, MethodInfo.Create(nameof(GetAllKontosAsync)));
        }

        public async Task<List<KontoView>> SearchKontosAsync(string query)
        {
            return await ExecuteWithResultAsync<List<KontoView>>(async (ctx) =>
            {
                var sql = @"
                    SELECT * FROM [accounting].[Konto]
                    WHERE Code LIKE @Query OR Name LIKE @Query
                    ORDER BY Code";

                var searchPattern = $"%{query}%";
                var kontos = await ctx.QueryAsync<Contract.Entities.Konto>(sql, new { Query = searchPattern });

                return kontos.Select(k => new KontoView
                {
                    Id = k.Id,
                    Code = k.Code,
                    Name = k.Name,
                    Category = k.Category,
                    IsFrequentlyUsed = k.IsFrequentlyUsed,
                    UsageCount = k.UsageCount
                }).ToList();
            }, MethodInfo.Create(nameof(SearchKontosAsync), new { query }));
        }

        public async Task<KontoView?> GetKontoByCodeAsync(string code)
        {
            return await ExecuteWithResultAsync<KontoView?>(async (ctx) =>
            {
                var query = "SELECT * FROM [accounting].[Konto] WHERE Code = @Code";
                var konto = await ctx.QueryFirstOrDefaultAsync<Contract.Entities.Konto>(query, new { Code = code });

                if (konto == null)
                    return null;

                return new KontoView
                {
                    Id = konto.Id,
                    Code = konto.Code,
                    Name = konto.Name,
                    Category = konto.Category,
                    IsFrequentlyUsed = konto.IsFrequentlyUsed,
                    UsageCount = konto.UsageCount
                };
            }, MethodInfo.Create(nameof(GetKontoByCodeAsync), new { code }));
        }

        public async Task<List<KontoView>> GetMostUsedKontosAsync(int limit = 10)
        {
            return await ExecuteWithResultAsync<List<KontoView>>(async (ctx) =>
            {
                var query = @"
                    SELECT TOP (@Limit) * FROM [accounting].[Konto]
                    WHERE IsFrequentlyUsed = 1 OR UsageCount > 0
                    ORDER BY UsageCount DESC, Code";

                var kontos = await ctx.QueryAsync<Contract.Entities.Konto>(query, new { Limit = limit });

                return kontos.Select(k => new KontoView
                {
                    Id = k.Id,
                    Code = k.Code,
                    Name = k.Name,
                    Category = k.Category,
                    IsFrequentlyUsed = k.IsFrequentlyUsed,
                    UsageCount = k.UsageCount
                }).ToList();
            }, MethodInfo.Create(nameof(GetMostUsedKontosAsync), new { limit }));
        }
    }
}
