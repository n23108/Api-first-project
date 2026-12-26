using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // GET api/products?page=1&pageSize=10&description=gold&categoryIds=1&minPrice=50&maxPrice=500
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductsDto>>> Search([FromQuery] ProductSearchQuery query)
        {
            return Ok(await _productService.GetProducts(query));
        }

        // GET api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductsDto>> GetById(int id)
        {
            var product = await _productService.GetProduct(id);
            return product == null ? NotFound() : Ok(product);
        }

        // POST api/products
        [HttpPost]
        public async Task<ActionResult<ProductsDto>> Create([FromBody] ProductsDto newProduct)
        {
            var result = await _productService.AddProduct(newProduct);
            return result.Status == ServiceStatus.Success
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
                : this.ToErrorResult(result.Status, result.Error);
        }

        // PUT api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductsDto updatedProduct)
        {
            return this.ToNoContentResult(await _productService.UpdateProduct(id, updatedProduct));
        }

        // DELETE api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return this.ToNoContentResult(await _productService.DeleteProduct(id));
        }
    }
}
