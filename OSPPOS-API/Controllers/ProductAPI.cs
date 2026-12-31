using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OSPPOS.Interfaces;
using OSPPOS.ViewModels;
using OSPPOS_Application.Interfaces;

namespace OSPPOS_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductApi(
        IProductServices productServices) : ControllerBase
    {
        private readonly IProductServices _productServices = productServices;


        // GET: api/ProductApi
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productServices.ViewProducts();

            return Ok(products);
        }


        // GET: api/ProductApi/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productServices.GetProduct(id);

            if (product == null)
                return NotFound(new
                {
                    message = "Product not found."
                });

            return Ok(product);
        }


        // POST: api/ProductApi
        [HttpPost]
        public async Task<IActionResult> AddProduct(
            [FromBody] AddProductVM model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _productServices.AddProduct(model);

            if (id <= 0)
                return BadRequest(new
                {
                    message = "Unable to add product."
                });

            return CreatedAtAction(
                nameof(GetProduct),
                new { id },
                new
                {
                    ProductId = id,
                    message = "Product added successfully."
                });
        }


        // PUT: api/ProductApi/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditProduct(
            int id,
            [FromBody] AddProductVM model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productServices.GetProduct(id);

            if (product == null)
                return NotFound(new
                {
                    message = "Product not found."
                });

            var result = await _productServices.EditProduct(id, model);

            if (result <= 0)
                return BadRequest(new
                {
                    message = "No changes were saved."
                });

            return Ok(new
            {
                message = "Product updated successfully."
            });
        }


        // PATCH: api/ProductApi/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var product = await _productServices.GetProduct(id);

            if (product == null)
                return NotFound(new
                {
                    message = "Product not found."
                });

            var result = await _productServices.ToggleActive(id);

            if (result <= 0)
                return BadRequest(new
                {
                    message = "Unable to update product status."
                });

            return Ok(new
            {
                message = "Product status updated successfully."
            });
        }


        // GET: api/ProductApi/generate-sku/5
        [HttpGet("generate-sku/{categoryId:int}")]
        public async Task<IActionResult> GenerateSKU(int categoryId)
        {
            var sku = await _productServices.GenerateSKU(categoryId);

            if (string.IsNullOrWhiteSpace(sku))
                return NotFound(new
                {
                    message = "Unable to generate SKU."
                });

            return Ok(new
            {
                SKU = sku
            });
        }
    }
}