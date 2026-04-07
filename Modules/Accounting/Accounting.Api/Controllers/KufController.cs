using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Api.Contract.Requests;
using Accounting.Api.Contract.Responses;
using Accounting.Domain.Contract.Commands;
using Start.Infrastructure;
using Start.Infrastructure.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Accounting.Domain.Managers;

namespace Accounting.Api.Controllers
{
    [Authorize]
    [Route("api/kuf")]
    [ApiController]
    public class KufController : BaseController
    {
        private readonly IKufManager _kufManager;
        private readonly IMapper _mapper;

        public KufController(IKufManager kufManager, IMapper mapper)
        {
            _kufManager = kufManager;
            _mapper = mapper;
        }

        [HttpPost("entries")]
        public async Task<IActionResult> CreateKufEntry([FromQuery] int userId, [FromBody] CreateKufEntryRequest request)
        {
            try
            {
                var command = new CreateKufEntryCommand
                {
                    InvoiceId = request.InvoiceId,
                    UserId = userId,
                    EntryDate = request.EntryDate,
                    Notes = request.Notes
                };

                var kufEntryId = await _kufManager.CreateKufEntryAsync(command);
                return Ok(new { KufEntryId = kufEntryId });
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

        [HttpGet("entries/invoice/{invoiceId}")]
        public async Task<IActionResult> GetKufEntriesByInvoice(int invoiceId)
        {
            try
            {
                var entries = await _kufManager.GetKufEntriesByInvoiceIdAsync(invoiceId);
                var response = _mapper.Map<List<KufEntryResponse>>(entries);
                return Ok(response);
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
