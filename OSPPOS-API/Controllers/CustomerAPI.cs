using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.ViewModels;
using OSPPOS_Application.Interfaces;

namespace OSPPOS_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerApi(
        ICustomerServices customerServices) : ControllerBase
    {
        private readonly ICustomerServices _customerServices = customerServices;


        // GET: api/CustomerApi
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _customerServices.ViewCustomers();

            return Ok(customers);
        }


        // GET: api/CustomerApi/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var customer = await _customerServices.GetCustomerById(id);

            if (customer == null)
                return NotFound(new
                {
                    message = "Customer not found."
                });

            return Ok(customer);
        }


        // GET: api/CustomerApi/public/{publicId}
        [HttpGet("public/{publicId}")]
        public async Task<IActionResult> GetCustomer(string publicId)
        {
            var customer = await _customerServices.GetCustomer(publicId);

            if (customer == null)
                return NotFound(new
                {
                    message = "Customer not found."
                });

            return Ok(customer);
        }


        // POST: api/CustomerApi
        [HttpPost]
        public async Task<IActionResult> AddCustomer(
            [FromBody] AddCustomerDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _customerServices.AddCustomer(model);

            if (id <= 0)
                return BadRequest(new
                {
                    message = "Unable to add customer."
                });

            return CreatedAtAction(
                nameof(GetCustomer),
                new { id },
                new
                {
                    CustomerId = id,
                    message = "Customer added successfully."
                });
        }


        // PUT: api/CustomerApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditCustomer(
            int id,
            [FromBody] EditCustomerDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var customer = await _customerServices.GetCustomerById(id);

            if (customer == null)
                return NotFound(new
                {
                    message = "Customer not found."
                });

            var result = await _customerServices.EditCustomer(id, model);

            if (result <= 0)
                return BadRequest(new
                {
                    message = "No changes were saved."
                });

            return Ok(new
            {
                message = "Customer updated successfully."
            });
        }


        // DELETE: api/CustomerApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _customerServices.GetCustomerById(id);

            if (customer == null)
                return NotFound(new
                {
                    message = "Customer not found."
                });

            var result = await _customerServices.DeleteCustomer(id);

            if (result <= 0)
                return BadRequest(new
                {
                    message = "Unable to deactivate customer."
                });

            return Ok(new
            {
                message = "Customer deactivated successfully."
            });
        }


        // DELETE: api/CustomerApi/public/{publicId}
        [HttpDelete("public/{publicId}")]
        public async Task<IActionResult> DeleteCustomer(string publicId)
        {
            var customer = await _customerServices.GetCustomer(publicId);

            if (customer == null)
                return NotFound(new
                {
                    message = "Customer not found."
                });

            var result = await _customerServices.DeleteCustomer(publicId);

            if (result <= 0)
                return BadRequest(new
                {
                    message = "Unable to deactivate customer."
                });

            return Ok(new
            {
                message = "Customer deactivated successfully."
            });
        }
    }
}