using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS_Application.DTO;
using OSPPOS_Application.Interfaces;
using OSPPOS_Application.Services;

namespace OSPPOS_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SalesAPI(
        ISalesServices salesServices) : ControllerBase
    {
        private readonly ISalesServices salesServ = salesServices;


        // GET: api/SalesApi
        [HttpGet]
        public async Task<IActionResult> GetSales()
        {
            var sales = await salesServ.ViewSales();

            return Ok(sales);
        }


        // GET: api/SalesApi/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSale(int id)
        {
            var sale = await salesServ.GetSale(id);

            if (sale == null)
                return NotFound(new
                {
                    message = "Sale not found."
                });

            return Ok(sale);
        }


        // POST: api/SalesApi
        [HttpPost]
        public async Task<IActionResult> AddSale(
            [FromBody] AddSaleDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await salesServ.AddSale(model);

            if (id <= 0)
                return BadRequest(new
                {
                    message = "Unable to complete sale."
                });

            return CreatedAtAction(
                nameof(GetSale),
                new { id },
                new
                {
                    SaleId = id,
                    message = "Sale completed successfully."
                });
        }


        // GET: api/SalesApi/5/details
        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetSaleDetails(int id)
        {
            var sale = await salesServ.GetSale(id);

            if (sale == null)
                return NotFound(new
                {
                    message = "Sale not found."
                });

            var details = await salesServ.GetSaleDetails(id);

            return Ok(details);
        }


        // GET: api/SalesApi/customer/5
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult> GetSalesByCustomer(
            int customerId)
        {
            var sales = await salesServ
                .GetSalesByCustomer(customerId);

            return Ok(sales);
        }


        // GET: api/SalesApi/date?date=2026-12-28
        [HttpGet("date")]
        public async Task<IActionResult> GetSalesByDate(
            [FromQuery] DateTime date)
        {
            var sales = await _salesServices.GetSalesByDate(date);

            return Ok(sales);
        }


        // PATCH: api/SalesApi/5/cancel
        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> CancelSale(int id)
        {
            var sale = await _salesServices.GetSale(id);

            if (sale == null)
                return NotFound(new
                {
                    message = "Sale not found."
                });

            var result = await _salesServices.CancelSale(id);

            if (result <= 0)
                return BadRequest(new
                {
                    message = "Unable to cancel sale."
                });

            return Ok(new
            {
                message = "Sale cancelled successfully."
            });
        }
    }
}