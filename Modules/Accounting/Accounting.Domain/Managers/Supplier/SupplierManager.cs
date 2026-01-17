using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Views;
using Start;
using Start.Common.Classes;
using Start.Infrastructure;
using Start.Infrastructure.Entites;

namespace Accounting.Domain.Managers
{
    public class SupplierManager : BaseManager, ISupplierManager
    {
        public SupplierManager(CustomConfigurationProvider appSettings) : base(appSettings)
        {
        }

        public async Task<SupplierView?> GetSupplierByJibAsync(string jibPib)
        {
            return await ExecuteWithResultAsync<SupplierView?>(async (ctx) =>
            {
                var query = "SELECT * FROM [accounting].[Supplier] WHERE JibPib = @JibPib";
                var supplier = await ctx.QueryFirstOrDefaultAsync<Contract.Entities.Supplier>(query, new { JibPib = jibPib });

                if (supplier == null)
                    return null;

                return new SupplierView
                {
                    Id = supplier.Id,
                    JibPib = supplier.JibPib,
                    Name = supplier.Name,
                    Address = supplier.Address,
                    City = supplier.City,
                    Country = supplier.Country
                };
            }, MethodInfo.Create(nameof(GetSupplierByJibAsync), new { jibPib }));
        }

        public async Task<int> CreateSupplierAsync(CreateSupplierCommand command)
        {
            return await ExecuteInTransactionWithResultAsync<int>(async (ctx) =>
            {
                // Check if supplier already exists
                var existing = await ctx.QueryFirstOrDefaultAsync<Contract.Entities.Supplier>(
                    "SELECT * FROM [accounting].[Supplier] WHERE JibPib = @JibPib",
                    new { command.JibPib }
                );

                if (existing != null)
                    throw new ArgumentException($"Supplier with JIB/PIB {command.JibPib} already exists");

                var supplier = new Contract.Entities.Supplier
                {
                    JibPib = command.JibPib,
                    Name = command.Name,
                    Address = command.Address,
                    City = command.City,
                    Country = command.Country,
                    CreatedAt = DateTime.UtcNow
                };

                var supplierId = await ctx.InsertAsync(supplier);
                return (int)supplierId;
            }, MethodInfo.Create(nameof(CreateSupplierAsync), command));
        }

        public async Task<List<SupplierView>> GetAllSuppliersAsync()
        {
            return await ExecuteWithResultAsync<List<SupplierView>>(async (ctx) =>
            {
                var query = "SELECT * FROM [accounting].[Supplier] ORDER BY Name";
                var suppliers = await ctx.QueryAsync<Contract.Entities.Supplier>(query);

                return suppliers.Select(s => new SupplierView
                {
                    Id = s.Id,
                    JibPib = s.JibPib,
                    Name = s.Name,
                    Address = s.Address,
                    City = s.City,
                    Country = s.Country
                }).ToList();
            }, MethodInfo.Create(nameof(GetAllSuppliersAsync)));
        }
    }
}
