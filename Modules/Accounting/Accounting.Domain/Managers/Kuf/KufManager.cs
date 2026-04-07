using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Entities;
using Accounting.Domain.Contract.Enums;
using Accounting.Domain.Contract.Views;
using Start;
using Start.Common.Classes;
using Start.Infrastructure;
using Start.Infrastructure.Entites;

namespace Accounting.Domain.Managers
{
    public class KufManager : BaseManager, IKufManager
    {
        public KufManager(CustomConfigurationProvider appSettings) : base(appSettings)
        {
        }

        public async Task<int> CreateKufEntryAsync(CreateKufEntryCommand command)
        {
            return await ExecuteInTransactionWithResultAsync<int>(async (ctx) =>
            {
                // Verify invoice exists (GetAsync automatically validates CompanyId)
                var invoice = await ctx.GetAsync<Contract.Entities.Invoice>(command.InvoiceId);
                if (invoice == null)
                    throw new ArgumentException($"Invoice with ID {command.InvoiceId} not found");

                var kufEntry = new KufEntry
                {
                    InvoiceId = command.InvoiceId,
                    UserId = command.UserId,
                    EntryDate = command.EntryDate,
                    Status = KufEntryStatus.Pending,
                    Notes = command.Notes,
                    CreatedAt = DateTime.UtcNow
                };

                var kufEntryId = await ctx.InsertAsync(kufEntry);

                // TODO: Submit to actual KUF system
                // For now, automatically mark as submitted
                await ctx.QueryAsync<KufEntry>(
                    "UPDATE [accounting].[KufEntry] SET Status = @Status WHERE Id = @Id",
                    new { Status = KufEntryStatus.Submitted, Id = kufEntryId }
                );

                return (int)kufEntryId;
            }, MethodInfo.Create(nameof(CreateKufEntryAsync), command));
        }

        public async Task<List<KufEntryView>> GetKufEntriesByInvoiceIdAsync(int invoiceId)
        {
            return await ExecuteWithResultAsync<List<KufEntryView>>(async (ctx) =>
            {
                // GetAsync automatically validates CompanyId via ICompanyScoped
                var invoice = await ctx.GetAsync<Contract.Entities.Invoice>(invoiceId);
                if (invoice == null)
                    throw new ArgumentException($"Invoice with ID {invoiceId} not found");

                var query = "SELECT * FROM [accounting].[KufEntry] WHERE InvoiceId = @InvoiceId ORDER BY CreatedAt DESC";
                var entries = await ctx.QueryAsync<KufEntry>(query, new { InvoiceId = invoiceId });

                return entries.Select(e => new KufEntryView
                {
                    Id = e.Id,
                    InvoiceId = e.InvoiceId,
                    EntryDate = e.EntryDate,
                    Status = e.Status,
                    Notes = e.Notes,
                    CreatedAt = e.CreatedAt
                }).ToList();
            }, MethodInfo.Create(nameof(GetKufEntriesByInvoiceIdAsync), new { invoiceId }));
        }
    }
}
