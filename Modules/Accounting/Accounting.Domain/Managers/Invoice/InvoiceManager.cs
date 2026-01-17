using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Entities;
using Accounting.Domain.Contract.Enums;
using Accounting.Domain.Contract.Views;
using Start;
using Start.Common.Classes;
using Start.Infrastructure.Entites;

namespace Accounting.Domain.Managers
{
    public class InvoiceManager : BaseManager, IInvoiceManager
    {
        public InvoiceManager(CustomConfigurationProvider appSettings) : base(appSettings)
        {
        }

        public async Task<int> CreateInvoiceAsync(CreateInvoiceCommand command)
        {
            return await ExecuteInTransactionWithResultAsync<int>(async (ctx) =>
            {
                // Create invoice
                var invoice = new Contract.Entities.Invoice
                {
                    UserId = command.UserId,
                    UploadId = command.UploadId,
                    SupplierJibPib = command.SupplierJibPib,
                    SupplierName = command.SupplierName,
                    SupplierAddress = command.SupplierAddress,
                    SupplierCity = command.SupplierCity,
                    SupplierCountry = command.SupplierCountry,
                    CustomerJibPib = command.CustomerJibPib,
                    CustomerName = command.CustomerName,
                    CustomerAddress = command.CustomerAddress,
                    CustomerCity = command.CustomerCity,
                    CustomerCountry = command.CustomerCountry,
                    IssueDate = command.IssueDate,
                    BookingDate = command.BookingDate,
                    DueDate = command.DueDate,
                    Subtotal = command.Subtotal,
                    VatTotal = command.VatTotal,
                    Total = command.Total,
                    Status = command.Status,
                    CreatedAt = DateTime.UtcNow
                };

                var invoiceId = await ctx.InsertAsync(invoice);

                // Create line items
                foreach (var lineItemCmd in command.LineItems)
                {
                    // Get konto details
                    var konto = await ctx.QueryFirstOrDefaultAsync<Konto>(
                        "SELECT * FROM [accounting].[Konto] WHERE Code = @Code",
                        new { Code = lineItemCmd.KontoCode }
                    );

                    var lineItem = new LineItem
                    {
                        InvoiceId = (int)invoiceId,
                        KontoId = konto?.Id,
                        KontoCode = lineItemCmd.KontoCode,
                        KontoName = konto?.Name ?? string.Empty,
                        Description = lineItemCmd.Description,
                        Amount = lineItemCmd.Amount,
                        Vat = lineItemCmd.Vat,
                        VatAmount = lineItemCmd.VatAmount,
                        Total = lineItemCmd.Total,
                        CreatedAt = DateTime.UtcNow
                    };

                    await ctx.InsertAsync(lineItem);

                    // Increment konto usage count
                    if (konto != null)
                    {
                        await ctx.QueryAsync<Konto>(
                            "UPDATE [accounting].[Konto] SET UsageCount = UsageCount + 1 WHERE Id = @Id",
                            new { konto.Id }
                        );
                    }
                }

                return (int)invoiceId;
            }, MethodInfo.Create(nameof(CreateInvoiceAsync), command));
        }

        public async Task UpdateInvoiceAsync(UpdateInvoiceCommand command)
        {
            await ExecuteInTransactionAsync(async (ctx) =>
            {
                var invoice = await ctx.GetAsync<Contract.Entities.Invoice>(command.Id);
                if (invoice == null)
                    throw new ArgumentException($"Invoice with ID {command.Id} not found");

                // Update invoice
                invoice.SupplierJibPib = command.SupplierJibPib;
                invoice.SupplierName = command.SupplierName;
                invoice.SupplierAddress = command.SupplierAddress;
                invoice.SupplierCity = command.SupplierCity;
                invoice.SupplierCountry = command.SupplierCountry;
                invoice.CustomerJibPib = command.CustomerJibPib;
                invoice.CustomerName = command.CustomerName;
                invoice.CustomerAddress = command.CustomerAddress;
                invoice.CustomerCity = command.CustomerCity;
                invoice.CustomerCountry = command.CustomerCountry;
                invoice.IssueDate = command.IssueDate;
                invoice.BookingDate = command.BookingDate;
                invoice.DueDate = command.DueDate;
                invoice.Subtotal = command.Subtotal;
                invoice.VatTotal = command.VatTotal;
                invoice.Total = command.Total;
                invoice.Status = command.Status;
                invoice.UpdatedAt = DateTime.UtcNow;

                await ctx.UpdateAsync(invoice);

                // Delete existing line items
                await ctx.QueryAsync<Invoice>(
                    "DELETE FROM [accounting].[LineItem] WHERE InvoiceId = @InvoiceId",
                    new { InvoiceId = command.Id }
                );

                // Create new line items
                foreach (var lineItemCmd in command.LineItems)
                {
                    var konto = await ctx.QueryFirstOrDefaultAsync<Konto>(
                        "SELECT * FROM [accounting].[Konto] WHERE Code = @Code",
                        new { Code = lineItemCmd.KontoCode }
                    );

                    var lineItem = new LineItem
                    {
                        InvoiceId = command.Id,
                        KontoId = konto?.Id,
                        KontoCode = lineItemCmd.KontoCode,
                        KontoName = konto?.Name ?? string.Empty,
                        Description = lineItemCmd.Description,
                        Amount = lineItemCmd.Amount,
                        Vat = lineItemCmd.Vat,
                        VatAmount = lineItemCmd.VatAmount,
                        Total = lineItemCmd.Total,
                        CreatedAt = DateTime.UtcNow
                    };

                    await ctx.InsertAsync(lineItem);
                }
            }, MethodInfo.Create(nameof(UpdateInvoiceAsync), command));
        }

        public async Task DeleteInvoiceAsync(int invoiceId)
        {
            await ExecuteInTransactionAsync(async (ctx) =>
            {
                // Delete line items first
                await ctx.QueryAsync<Invoice>(
                    "DELETE FROM [accounting].[LineItem] WHERE InvoiceId = @InvoiceId",
                    new { InvoiceId = invoiceId }
                );

                // Delete invoice
                //await ctx.DeleteAsync<Contract.Entities.Invoice>(invoiceId);
            }, MethodInfo.Create(nameof(DeleteInvoiceAsync), new { invoiceId }));
        }

        public async Task<InvoiceView?> GetInvoiceByIdAsync(int invoiceId)
        {
            return await ExecuteWithResultAsync<InvoiceView?>(async (ctx) =>
            {
                var invoice = await ctx.GetAsync<Contract.Entities.Invoice>(invoiceId);
                if (invoice == null)
                    return null;

                // Get line items
                var lineItems = await ctx.QueryAsync<LineItem>(
                    "SELECT * FROM [accounting].[LineItem] WHERE InvoiceId = @InvoiceId",
                    new { InvoiceId = invoiceId }
                );

                return new InvoiceView
                {
                    Id = invoice.Id,
                    UserId = invoice.UserId,
                    UploadId = invoice.UploadId,
                    Supplier = new SupplierView
                    {
                        JibPib = invoice.SupplierJibPib,
                        Name = invoice.SupplierName,
                        Address = invoice.SupplierAddress,
                        City = invoice.SupplierCity,
                        Country = invoice.SupplierCountry
                    },
                    Customer = new CustomerView
                    {
                        JibPib = invoice.CustomerJibPib,
                        Name = invoice.CustomerName,
                        Address = invoice.CustomerAddress,
                        City = invoice.CustomerCity,
                        Country = invoice.CustomerCountry
                    },
                    Dates = new InvoiceDatesView
                    {
                        IssueDate = invoice.IssueDate,
                        BookingDate = invoice.BookingDate,
                        DueDate = invoice.DueDate
                    },
                    LineItems = lineItems.Select(li => new LineItemView
                    {
                        Id = li.Id,
                        InvoiceId = li.InvoiceId,
                        Konto = new KontoView
                        {
                            Code = li.KontoCode,
                            Name = li.KontoName
                        },
                        Description = li.Description,
                        Amount = li.Amount,
                        Vat = li.Vat,
                        VatAmount = li.VatAmount,
                        Total = li.Total
                    }).ToList(),
                    Totals = new InvoiceTotalsView
                    {
                        Subtotal = invoice.Subtotal,
                        VatTotal = invoice.VatTotal,
                        Total = invoice.Total
                    },
                    Status = invoice.Status,
                    CreatedAt = invoice.CreatedAt,
                    UpdatedAt = invoice.UpdatedAt
                };
            }, MethodInfo.Create(nameof(GetInvoiceByIdAsync), new { invoiceId }));
        }

        public async Task<(List<InvoiceView> Items, int Total)> GetInvoicesAsync(int userId, int page, int size, string? status = null)
        {
            return await ExecuteWithResultAsync<(List<InvoiceView>, int)>(async (ctx) =>
            {
                var offset = page * size;
                var whereClause = "WHERE UserId = @UserId";
                var parameters = new Dictionary<string, object> { { "UserId", userId } };

                if (!string.IsNullOrEmpty(status) && Enum.TryParse<InvoiceStatus>(status, true, out var statusEnum))
                {
                    whereClause += " AND Status = @Status";
                    parameters.Add("Status", statusEnum);
                }

                // Get total count
                var countQuery = $"SELECT COUNT(*) FROM [accounting].[Invoice] {whereClause}";
                var total = await ctx.ExecuteAsync(countQuery, parameters);

                // Get invoices
                var query = $@"
                    SELECT * FROM [accounting].[Invoice]
                    {whereClause}
                    ORDER BY CreatedAt DESC
                    OFFSET @Offset ROWS FETCH NEXT @Size ROWS ONLY";

                parameters.Add("Offset", offset);
                parameters.Add("Size", size);

                var invoices = await ctx.QueryAsync<Contract.Entities.Invoice>(query, parameters);

                var invoiceViews = new List<InvoiceView>();
                foreach (var invoice in invoices)
                {
                    var lineItems = await ctx.QueryAsync<LineItem>(
                        "SELECT * FROM [accounting].[LineItem] WHERE InvoiceId = @InvoiceId",
                        new { InvoiceId = invoice.Id }
                    );

                    invoiceViews.Add(new InvoiceView
                    {
                        Id = invoice.Id,
                        UserId = invoice.UserId,
                        UploadId = invoice.UploadId,
                        Supplier = new SupplierView
                        {
                            JibPib = invoice.SupplierJibPib,
                            Name = invoice.SupplierName,
                            Address = invoice.SupplierAddress,
                            City = invoice.SupplierCity,
                            Country = invoice.SupplierCountry
                        },
                        Customer = new CustomerView
                        {
                            JibPib = invoice.CustomerJibPib,
                            Name = invoice.CustomerName,
                            Address = invoice.CustomerAddress,
                            City = invoice.CustomerCity,
                            Country = invoice.CustomerCountry
                        },
                        Dates = new InvoiceDatesView
                        {
                            IssueDate = invoice.IssueDate,
                            BookingDate = invoice.BookingDate,
                            DueDate = invoice.DueDate
                        },
                        LineItems = lineItems.Select(li => new LineItemView
                        {
                            Id = li.Id,
                            InvoiceId = li.InvoiceId,
                            Konto = new KontoView
                            {
                                Code = li.KontoCode,
                                Name = li.KontoName
                            },
                            Description = li.Description,
                            Amount = li.Amount,
                            Vat = li.Vat,
                            VatAmount = li.VatAmount,
                            Total = li.Total
                        }).ToList(),
                        Totals = new InvoiceTotalsView
                        {
                            Subtotal = invoice.Subtotal,
                            VatTotal = invoice.VatTotal,
                            Total = invoice.Total
                        },
                        Status = invoice.Status,
                        CreatedAt = invoice.CreatedAt,
                        UpdatedAt = invoice.UpdatedAt
                    });
                }

                return (invoiceViews, total);
            }, MethodInfo.Create(nameof(GetInvoicesAsync), new { userId, page, size, status }));
        }

        public async Task<string> UploadInvoiceImageAsync(int userId, string base64Image)
        {
            return await ExecuteWithResultAsync<string>(async (ctx) =>
            {
                // Generate unique upload ID
                var uploadId = Guid.NewGuid().ToString();

                // TODO: Save image to file storage (Azure Blob, AWS S3, or local filesystem)
                // For now, we'll just return the upload ID
                // In production, you would save the base64 image and store the path

                return uploadId;
            }, MethodInfo.Create(nameof(UploadInvoiceImageAsync), new { userId }));
        }

        public async Task<InvoiceView?> ParseUploadedInvoiceAsync(string uploadId)
        {
            return await ExecuteWithResultAsync<InvoiceView?>(async (ctx) =>
            {
                // TODO: Implement OCR parsing logic
                // This would use Tesseract.NET or Azure Computer Vision API
                // to extract invoice data from the uploaded image

                // For now, return a mock invoice structure
                return new InvoiceView
                {
                    UploadId = uploadId,
                    Supplier = new SupplierView(),
                    Customer = new CustomerView(),
                    Dates = new InvoiceDatesView
                    {
                        IssueDate = DateTime.UtcNow,
                        BookingDate = DateTime.UtcNow
                    },
                    LineItems = new List<LineItemView>(),
                    Totals = new InvoiceTotalsView(),
                    Status = InvoiceStatus.Draft
                };
            }, MethodInfo.Create(nameof(ParseUploadedInvoiceAsync), new { uploadId }));
        }
    }
}
