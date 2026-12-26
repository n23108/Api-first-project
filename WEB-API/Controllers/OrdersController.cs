using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;

        public OrdersController(IOrdersService ordersService)
        {
            _ordersService = ordersService;
        }

        // GET api/orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAll()
        {
            return Ok(await _ordersService.GetAllOrders());
        }

        // GET api/orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDto>> GetById(int id)
        {
            var order = await _ordersService.GetOrder(id);
            return order == null ? NotFound() : Ok(order);
        }

        // POST api/orders
        [HttpPost]
        public async Task<ActionResult<OrderResponseDto>> Create([FromBody] OrderRequestDto newOrder)
        {
            var result = await _ordersService.AddOrder(newOrder);
            return result.Status == ServiceStatus.Success
                ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
                : this.ToErrorResult(result.Status, result.Error);
        }

        // PUT api/orders/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Replace(int id, [FromBody] OrderRequestDto replacement)
        {
            return this.ToNoContentResult(await _ordersService.ReplaceOrder(id, replacement));
        }

        // DELETE api/orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return this.ToNoContentResult(await _ordersService.DeleteOrder(id));
        }
    }
}
