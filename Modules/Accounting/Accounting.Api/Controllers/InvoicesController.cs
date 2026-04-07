using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Api.Contract.Requests;
using Accounting.Api.Contract.Responses;
using Accounting.Domain.Contract.Commands;
using Accounting.Domain.Contract.Enums;
using Start.Infrastructure;
using Start.Infrastructure.Exceptions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Accounting.Domain.Managers;

namespace Accounting.Api.Controllers
{
    [Authorize]
    [Route("api/invoices")]
    [ApiController]
    public class InvoicesController : BaseController
    {
        private readonly IInvoiceManager _invoiceManager;
        private readonly IMapper _mapper;

        public InvoicesController(IInvoiceManager invoiceManager, IMapper mapper)
        {
            _invoiceManager = invoiceManager;
            _mapper = mapper;
        }

        [AllowAnonymous]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadAndParseInvoice([FromBody] UploadRequest request)
        {
            try
            {
                var userId = 1;
                var invoice = await _invoiceManager.UploadAndParseInvoiceAsync(userId, request.Image);
                var response = _mapper.Map<InvoiceResponse>(invoice);
                return Ok(response);
            }
            catch (UnauthorizedException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = "Failed to process invoice.", Details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices(
            [FromQuery] int userId,
            [FromQuery] int page = 0,
            [FromQuery] int size = 20,
            [FromQuery] string? status = null)
        {
            try
            {
                var (items, total) = await _invoiceManager.GetInvoicesAsync(userId, page, size, status);

                var response = new InvoicePageResponse
                {
                    Items = _mapper.Map<System.Collections.Generic.List<InvoiceResponse>>(items),
                    Total = total,
                    Page = page,
                    Size = size
                };

                return Ok(response);
            }
            catch (UnauthorizedException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            try
            {
                var invoice = await _invoiceManager.GetInvoiceByIdAsync(id);

                if (invoice == null)
                {
                    return NotFound($"Invoice with ID {id} not found.");
                }

                var response = _mapper.Map<InvoiceResponse>(invoice);
                return Ok(response);
            }
            catch (UnauthorizedException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromQuery] int userId, [FromBody] CreateInvoiceRequest request)
        {
            try
            {
                var command = new CreateInvoiceCommand
                {
                    UserId = userId,
                    UploadId = request.UploadId,
                    SupplierJibPib = request.Supplier.JibPib,
                    SupplierName = request.Supplier.Name,
                    SupplierAddress = request.Supplier.Address,
                    SupplierCity = request.Supplier.City,
                    SupplierCountry = request.Supplier.Country,
                    CustomerJibPib = request.Customer.JibPib,
                    CustomerName = request.Customer.Name,
                    CustomerAddress = request.Customer.Address,
                    CustomerCity = request.Customer.City,
                    CustomerCountry = request.Customer.Country,
                    IssueDate = request.Dates.IssueDate,
                    BookingDate = request.Dates.BookingDate,
                    DueDate = request.Dates.DueDate,
                    Subtotal = request.Totals.Subtotal,
                    VatTotal = request.Totals.VatTotal,
                    Total = request.Totals.Total,
                    Status = Enum.Parse<InvoiceStatus>(request.Status, true),
                    LineItems = request.LineItems.Select(li => new LineItemCommand
                    {
                        KontoCode = li.KontoCode,
                        Description = li.Description,
                        Amount = li.Amount,
                        Vat = li.Vat,
                        VatAmount = li.VatAmount,
                        Total = li.Total
                    }).ToList()
                };

                var invoiceId = await _invoiceManager.CreateInvoiceAsync(command);
                return Ok(new { InvoiceId = invoiceId });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoice(int id, [FromBody] UpdateInvoiceRequest request)
        {
            try
            {
                if (request.Id != id)
                {
                    return BadRequest("ID mismatch.");
                }

                var command = new UpdateInvoiceCommand
                {
                    Id = request.Id,
                    SupplierJibPib = request.Supplier.JibPib,
                    SupplierName = request.Supplier.Name,
                    SupplierAddress = request.Supplier.Address,
                    SupplierCity = request.Supplier.City,
                    SupplierCountry = request.Supplier.Country,
                    CustomerJibPib = request.Customer.JibPib,
                    CustomerName = request.Customer.Name,
                    CustomerAddress = request.Customer.Address,
                    CustomerCity = request.Customer.City,
                    CustomerCountry = request.Customer.Country,
                    IssueDate = request.Dates.IssueDate,
                    BookingDate = request.Dates.BookingDate,
                    DueDate = request.Dates.DueDate,
                    Subtotal = request.Totals.Subtotal,
                    VatTotal = request.Totals.VatTotal,
                    Total = request.Totals.Total,
                    Status = Enum.Parse<InvoiceStatus>(request.Status, true),
                    LineItems = request.LineItems.Select(li => new LineItemCommand
                    {
                        KontoCode = li.KontoCode,
                        Description = li.Description,
                        Amount = li.Amount,
                        Vat = li.Vat,
                        VatAmount = li.VatAmount,
                        Total = li.Total
                    }).ToList()
                };

                await _invoiceManager.UpdateInvoiceAsync(command);
                return Ok(new { Success = true });
            }
            catch (UnauthorizedException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            try
            {
                await _invoiceManager.DeleteInvoiceAsync(id);
                return Ok(new { Success = true });
            }
            catch (UnauthorizedException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
