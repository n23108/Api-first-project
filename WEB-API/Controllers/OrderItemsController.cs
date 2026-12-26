using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/orders/{orderId}/items")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemsService _orderItemsService;

        public OrderItemsController(IOrderItemsService orderItemsService)
        {
            _orderItemsService = orderItemsService;
        }

        // GET api/orders/5/items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItemResponseDto>>> GetAll(int orderId)
        {
            var result = await _orderItemsService.GetOrderItems(orderId);
            return result.Status == ServiceStatus.Success
                ? Ok(result.Value)
                : this.ToErrorResult(result.Status, result.Error);
        }

        // GET api/orders/5/items/7
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItemResponseDto>> GetById(int orderId, int id)
        {
            var item = await _orderItemsService.GetOrderItem(orderId, id);
            return item == null ? NotFound() : Ok(item);
        }

        // POST api/orders/5/items
        [HttpPost]
        public async Task<ActionResult<OrderItemResponseDto>> Create(int orderId, [FromBody] OrderItemRequestDto newItem)
        {
            var result = await _orderItemsService.AddOrderItem(orderId, newItem);
            return result.Status == ServiceStatus.Success
                ? CreatedAtAction(nameof(GetById), new { orderId, id = result.Value!.Id }, result.Value)
                : this.ToErrorResult(result.Status, result.Error);
        }

        // PUT api/orders/5/items/7
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int orderId, int id, [FromBody] OrderItemRequestDto updatedItem)
        {
            return this.ToNoContentResult(await _orderItemsService.UpdateOrderItem(orderId, id, updatedItem));
        }

        // DELETE api/orders/5/items/7
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int orderId, int id)
        {
            return this.ToNoContentResult(await _orderItemsService.DeleteOrderItem(orderId, id));
        }
    }
}
