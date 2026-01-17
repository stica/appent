using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Api.Contract.Responses;
using Accounting.Domain.Contract.Commands;
using Start.Infrastructure;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Accounting.Domain.Managers;

namespace Accounting.Api.Controllers
{
    [Authorize]
    [Route("api/suppliers")]
    [ApiController]
    public class SuppliersController : BaseController
    {
        private readonly ISupplierManager _supplierManager;
        private readonly IMapper _mapper;

        public SuppliersController(ISupplierManager supplierManager, IMapper mapper)
        {
            _supplierManager = supplierManager;
            _mapper = mapper;
        }

        [HttpGet("by-jib/{jib}")]
        public async Task<IActionResult> GetSupplierByJib(string jib)
        {
            try
            {
                var supplier = await _supplierManager.GetSupplierByJibAsync(jib);

                if (supplier == null)
                {
                    return NotFound($"Supplier with JIB/PIB {jib} not found.");
                }

                var response = _mapper.Map<SupplierResponse>(supplier);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            try
            {
                var suppliers = await _supplierManager.GetAllSuppliersAsync();
                var response = _mapper.Map<List<SupplierResponse>>(suppliers);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierCommand command)
        {
            try
            {
                var supplierId = await _supplierManager.CreateSupplierAsync(command);
                return Ok(new { SupplierId = supplierId });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
