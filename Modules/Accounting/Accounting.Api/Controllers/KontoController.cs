using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Api.Contract.Responses;
using Start.Infrastructure;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Accounting.Domain.Managers;

namespace Accounting.Api.Controllers
{
    [Authorize]
    [Route("api/konto")]
    [ApiController]
    public class KontoController : BaseController
    {
        private readonly IKontoManager _kontoManager;
        private readonly IMapper _mapper;

        public KontoController(IKontoManager kontoManager, IMapper mapper)
        {
            _kontoManager = kontoManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllKontos()
        {
            try
            {
                var kontos = await _kontoManager.GetAllKontosAsync();
                var response = _mapper.Map<List<KontoResponse>>(kontos);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchKontos([FromQuery] string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                return BadRequest("Search query is required.");
            }

            try
            {
                var kontos = await _kontoManager.SearchKontosAsync(q);
                var response = _mapper.Map<List<KontoResponse>>(kontos);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> GetKontoByCode(string code)
        {
            try
            {
                var konto = await _kontoManager.GetKontoByCodeAsync(code);

                if (konto == null)
                {
                    return NotFound($"Konto with code {code} not found.");
                }

                var response = _mapper.Map<KontoResponse>(konto);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("most-used")]
        public async Task<IActionResult> GetMostUsedKontos([FromQuery] int limit = 10)
        {
            try
            {
                var kontos = await _kontoManager.GetMostUsedKontosAsync(limit);
                var response = _mapper.Map<List<KontoResponse>>(kontos);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
