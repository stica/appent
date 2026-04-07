using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Entities;
using Accounting.Domain.Contract.Enums;
using Accounting.Domain.Contract.Views;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Start;
using Start.Common.Classes;
using Start.Infrastructure;
using Start.Infrastructure.Entites;

namespace Accounting.Domain.Managers
{
    public class InvoiceManager : BaseManager, IInvoiceManager
    {
        private readonly IConfiguration _configuration;
        private readonly string _uploadPath;

        public InvoiceManager(CustomConfigurationProvider appSettings, IConfiguration configuration) : base(appSettings)
        {
            _configuration = configuration;
            _uploadPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads");
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        public async Task<int> CreateInvoiceAsync(CreateInvoiceCommand command)
        {
            return await ExecuteInTransactionWithResultAsync<int>(async (ctx) =>
            {
                // Create invoice
                var invoice = new Contract.Entities.Invoice
                {
                    UserId = command.UserId,
                    CompanyId = CurrentCompanyId,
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

                ValidateCompanyAccess(invoice.CompanyId);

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
                var invoice = await ctx.GetAsync<Contract.Entities.Invoice>(invoiceId);
                if (invoice == null)
                    throw new ArgumentException($"Invoice with ID {invoiceId} not found");

                ValidateCompanyAccess(invoice.CompanyId);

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

                ValidateCompanyAccess(invoice.CompanyId);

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
                var whereClause = "WHERE CompanyId = @CompanyId AND UserId = @UserId";
                var parameters = new Dictionary<string, object>
                {
                    { "CompanyId", CurrentCompanyId },
                    { "UserId", userId }
                };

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
                var uploadId = Guid.NewGuid().ToString();

                var imageBytes = Convert.FromBase64String(base64Image);
                var extension = DetectFileExtension(imageBytes);
                var filePath = Path.Combine(_uploadPath, $"{uploadId}{extension}");
                await File.WriteAllBytesAsync(filePath, imageBytes);

                return uploadId;
            }, MethodInfo.Create(nameof(UploadInvoiceImageAsync), new { userId }));
        }

        private static string DetectFileExtension(byte[] fileBytes)
        {
            if (fileBytes.Length < 4)
                return ".bin";

            // PDF: %PDF
            if (fileBytes[0] == 0x25 && fileBytes[1] == 0x50 && fileBytes[2] == 0x44 && fileBytes[3] == 0x46)
                return ".pdf";

            // JPEG: FF D8 FF
            if (fileBytes[0] == 0xFF && fileBytes[1] == 0xD8 && fileBytes[2] == 0xFF)
                return ".jpg";

            // PNG: 89 50 4E 47
            if (fileBytes[0] == 0x89 && fileBytes[1] == 0x50 && fileBytes[2] == 0x4E && fileBytes[3] == 0x47)
                return ".png";

            // BMP: 42 4D
            if (fileBytes[0] == 0x42 && fileBytes[1] == 0x4D)
                return ".bmp";

            // TIFF: 49 49 2A 00 (little-endian) or 4D 4D 00 2A (big-endian)
            if ((fileBytes[0] == 0x49 && fileBytes[1] == 0x49 && fileBytes[2] == 0x2A && fileBytes[3] == 0x00) ||
                (fileBytes[0] == 0x4D && fileBytes[1] == 0x4D && fileBytes[2] == 0x00 && fileBytes[3] == 0x2A))
                return ".tiff";

            return ".bin";
        }

        public async Task<InvoiceView?> ParseUploadedInvoiceAsync(string uploadId)
        {
            // Find the uploaded file (any supported extension)
            var filePath = Directory.GetFiles(_uploadPath, $"{uploadId}.*").FirstOrDefault();
            if (filePath == null || !File.Exists(filePath))
                return null;

            var endpoint = _configuration.GetSection("AzureFormRecognizer:Endpoint").Value;
            var apiKey = _configuration.GetSection("AzureFormRecognizer:ApiKey").Value;

            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(apiKey))
                throw new InvalidOperationException("Azure Form Recognizer configuration is missing.");

            var client = new DocumentAnalysisClient(new Uri(endpoint), new AzureKeyCredential(apiKey));

            using var fileStream = File.OpenRead(filePath);
            try
            {
            var operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-invoice", fileStream);


            var result = operation.Value;

            var invoice = new InvoiceView
            {
                UploadId = uploadId,
                Supplier = new SupplierView(),
                Customer = new CustomerView(),
                Dates = new InvoiceDatesView(),
                LineItems = new List<LineItemView>(),
                Totals = new InvoiceTotalsView(),
                Status = InvoiceStatus.Draft
            };

            foreach (var doc in result.Documents)
            {
                // --- Supplier (Vendor) ---
                if (doc.Fields.TryGetValue("VendorName", out var vendorName))
                    invoice.Supplier.Name = vendorName.Content ?? string.Empty;

                if (doc.Fields.TryGetValue("VendorTaxId", out var vendorTaxId))
                    invoice.Supplier.JibPib = vendorTaxId.Content ?? string.Empty;

                if (doc.Fields.TryGetValue("VendorAddress", out var vendorAddress))
                {
                    if (vendorAddress.FieldType == DocumentFieldType.Address && vendorAddress.Value.AsAddress() is var addr)
                    {
                        invoice.Supplier.Address = addr.StreetAddress ?? vendorAddress.Content ?? string.Empty;
                        invoice.Supplier.City = addr.City ?? string.Empty;
                        invoice.Supplier.Country = addr.CountryRegion ?? string.Empty;
                    }
                    else
                    {
                        invoice.Supplier.Address = vendorAddress.Content ?? string.Empty;
                    }
                }

                if (doc.Fields.TryGetValue("VendorAddressRecipient", out var vendorAddrRecipient))
                {
                    if (string.IsNullOrEmpty(invoice.Supplier.Name))
                        invoice.Supplier.Name = vendorAddrRecipient.Content ?? string.Empty;
                }

                // --- Customer ---
                if (doc.Fields.TryGetValue("CustomerName", out var customerName))
                    invoice.Customer.Name = customerName.Content ?? string.Empty;

                if (doc.Fields.TryGetValue("CustomerId", out var customerId))
                    invoice.Customer.JibPib = customerId.Content ?? string.Empty;

                if (doc.Fields.TryGetValue("CustomerTaxId", out var customerTaxId))
                {
                    if (string.IsNullOrEmpty(invoice.Customer.JibPib))
                        invoice.Customer.JibPib = customerTaxId.Content ?? string.Empty;
                }

                if (doc.Fields.TryGetValue("CustomerAddress", out var customerAddress))
                {
                    if (customerAddress.FieldType == DocumentFieldType.Address && customerAddress.Value.AsAddress() is var custAddr)
                    {
                        invoice.Customer.Address = custAddr.StreetAddress ?? customerAddress.Content ?? string.Empty;
                        invoice.Customer.City = custAddr.City ?? string.Empty;
                        invoice.Customer.Country = custAddr.CountryRegion ?? string.Empty;
                    }
                    else
                    {
                        invoice.Customer.Address = customerAddress.Content ?? string.Empty;
                    }
                }

                if (doc.Fields.TryGetValue("CustomerAddressRecipient", out var custAddrRecipient))
                {
                    if (string.IsNullOrEmpty(invoice.Customer.Name))
                        invoice.Customer.Name = custAddrRecipient.Content ?? string.Empty;
                }

                // --- Dates ---
                if (doc.Fields.TryGetValue("InvoiceDate", out var invoiceDate) && invoiceDate.FieldType == DocumentFieldType.Date)
                    invoice.Dates.IssueDate = invoiceDate.Value.AsDate().DateTime;

                if (doc.Fields.TryGetValue("DueDate", out var dueDate) && dueDate.FieldType == DocumentFieldType.Date)
                    invoice.Dates.DueDate = dueDate.Value.AsDate().DateTime;

                // BookingDate defaults to IssueDate (can be changed by user later)
                invoice.Dates.BookingDate = invoice.Dates.IssueDate;

                // --- Totals ---
                if (doc.Fields.TryGetValue("SubTotal", out var subTotal) && subTotal.FieldType == DocumentFieldType.Currency)
                    invoice.Totals.Subtotal = (decimal)subTotal.Value.AsCurrency().Amount;

                if (doc.Fields.TryGetValue("TotalTax", out var totalTax) && totalTax.FieldType == DocumentFieldType.Currency)
                    invoice.Totals.VatTotal = (decimal)totalTax.Value.AsCurrency().Amount;

                if (doc.Fields.TryGetValue("InvoiceTotal", out var invoiceTotal) && invoiceTotal.FieldType == DocumentFieldType.Currency)
                    invoice.Totals.Total = (decimal)invoiceTotal.Value.AsCurrency().Amount;

                // If subtotal is missing, calculate from total - vat
                if (invoice.Totals.Subtotal == 0 && invoice.Totals.Total > 0)
                    invoice.Totals.Subtotal = invoice.Totals.Total - invoice.Totals.VatTotal;

                // --- Line Items ---
                if (doc.Fields.TryGetValue("Items", out var itemsField) && itemsField.FieldType == DocumentFieldType.List)
                {
                    foreach (var itemField in itemsField.Value.AsList())
                    {
                        if (itemField.FieldType != DocumentFieldType.Dictionary)
                            continue;

                        var item = itemField.Value.AsDictionary();
                        var lineItem = new LineItemView
                        {
                            Konto = new KontoView(),
                            Description = string.Empty
                        };

                        if (item.TryGetValue("Description", out var desc))
                            lineItem.Description = desc.Content ?? string.Empty;

                        if (item.TryGetValue("ProductCode", out var productCode))
                        {
                            lineItem.Konto.Code = productCode.Content ?? string.Empty;
                        }

                        if (item.TryGetValue("Amount", out var amount) && amount.FieldType == DocumentFieldType.Currency)
                            lineItem.Amount = (decimal)amount.Value.AsCurrency().Amount;

                        if (item.TryGetValue("Tax", out var tax) && tax.FieldType == DocumentFieldType.Currency)
                        {
                            lineItem.VatAmount = (decimal)tax.Value.AsCurrency().Amount;
                        }
                        else if (item.TryGetValue("TaxRate", out var taxRate))
                        {
                            // If we have tax rate but not tax amount, calculate it
                            var content = taxRate.Content?.Replace("%", "").Trim();
                            if (decimal.TryParse(content, System.Globalization.NumberStyles.Any,
                                System.Globalization.CultureInfo.InvariantCulture, out var rate))
                            {
                                lineItem.Vat = rate;
                                lineItem.VatAmount = lineItem.Amount * rate / 100;
                            }
                        }

                        // Total per line item
                        lineItem.Total = lineItem.Amount + lineItem.VatAmount;

                        if (item.TryGetValue("Quantity", out var qty) && item.TryGetValue("UnitPrice", out var unitPrice))
                        {
                            // Quantity and UnitPrice available for reference
                            // Amount should already be Quantity * UnitPrice
                        }

                        invoice.LineItems.Add(lineItem);
                    }
                }
            }

            return invoice;
            }
                catch(Exception ex)
            {
                var b = ex;
                throw;
            }
        }

        public async Task<InvoiceView> UploadAndParseInvoiceAsync(int userId, string base64Image)
        {
            // 1. Save the file
            var uploadId = await UploadInvoiceImageAsync(userId, base64Image);

            // 2. Parse with Azure Form Recognizer
            var parsed = await ParseUploadedInvoiceAsync(uploadId);
            if (parsed == null)
                throw new InvalidOperationException("Failed to parse the uploaded invoice. The file may be corrupt or unreadable.");

            // 3. Save parsed invoice to database
            var command = new CreateInvoiceCommand
            {
                UserId = userId,
                UploadId = uploadId,
                SupplierJibPib = parsed.Supplier.JibPib,
                SupplierName = parsed.Supplier.Name,
                SupplierAddress = parsed.Supplier.Address,
                SupplierCity = parsed.Supplier.City,
                SupplierCountry = parsed.Supplier.Country,
                CustomerJibPib = parsed.Customer.JibPib,
                CustomerName = parsed.Customer.Name,
                CustomerAddress = parsed.Customer.Address,
                CustomerCity = parsed.Customer.City,
                CustomerCountry = parsed.Customer.Country,
                IssueDate = parsed.Dates.IssueDate,
                BookingDate = parsed.Dates.BookingDate,
                DueDate = parsed.Dates.DueDate,
                Subtotal = parsed.Totals.Subtotal,
                VatTotal = parsed.Totals.VatTotal,
                Total = parsed.Totals.Total,
                Status = InvoiceStatus.Draft,
                LineItems = parsed.LineItems.Select(li => new LineItemCommand
                {
                    KontoCode = li.Konto.Code,
                    Description = li.Description,
                    Amount = li.Amount,
                    Vat = li.Vat,
                    VatAmount = li.VatAmount,
                    Total = li.Total
                }).ToList()
            };

            var invoiceId = await CreateInvoiceAsync(command);

            // 4. Return the full invoice from database
            var savedInvoice = await GetInvoiceByIdAsync(invoiceId);
            if (savedInvoice == null)
                throw new InvalidOperationException("Invoice was created but could not be retrieved.");

            return savedInvoice;
        }
    }
}
