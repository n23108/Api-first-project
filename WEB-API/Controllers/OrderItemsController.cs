using Microsoft.AspNetCore.Mvc;
using Entities;
using Services;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemsService _orderItemsService;
        // GET: api/<OrderItemsController>
        public OrderItemsController(IOrderItemsService orderItemsService)
        {
            _orderItemsService = orderItemsService;
        }

        // GET: api/<OrderItemsController>
        [HttpGet]
        public async Task<IEnumerable<OrderItemsDto>> Get()
        {
            return await _orderItemsService.GetAllOrderItems();
        }

        // GET api/<OrderItemsController>/5
        [HttpGet("{id}")]
        public async Task<OrderItemsDto> Get(int id)
        {
            return await _orderItemsService.GetOrderItem(id);
        }

        // POST api/<OrderItemsController>
        [HttpPost]
        public async Task Post([FromBody] OrderItemsDto orderItem)
        {
            await _orderItemsService.AddOrderItem(orderItem);
        }

        // PUT api/<OrderItemsController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] OrderItemsDto orderItem)
        {
            await _orderItemsService.UpdateOrderItem(id, orderItem);
        }

        // DELETE api/<OrderItemsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
