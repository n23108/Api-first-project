using Microsoft.AspNetCore.Mvc;
using Services;
using Entities;
using DTOs;

using System.Threading.Tasks;
using System.Collections.Generic;  
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WEB_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersService _ordersService;

        public OrdersController(IOrdersService ordersService)
        {
            _ordersService = ordersService;
        }

        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<IEnumerable<OrdersDto>> Get()
        {
            return await _ordersService.GetAllOrders();
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrdersDto>> Get(int id)
        {
            var order = await _ordersService.GetOrder(id);
            if (order == null)
            {
                return NotFound();
            }
            return order;
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<OrdersDto>> Post([FromBody] OrdersDto order)
        {
            await _ordersService.AddOrder(order);
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);


        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public async   Task<IActionResult>  Put(int id, [FromBody] OrdersDto value)
        {
            var existingOrder = await _ordersService.GetOrder(id);
            if (existingOrder == null)
            {
                return NotFound();
            }
            
            if (value == null)
            {
                return BadRequest("Invalid order data.");
            }
            await _ordersService.UpdateOrder(id, value);
            return NoContent();
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {

        }
    }
}
