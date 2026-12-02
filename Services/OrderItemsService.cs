using DTOs;
//fix: Removed the duplicate using line (Repositories is already imported at the bottom of the list)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities;
using Repositories;
namespace Services
{
    public class OrderItemsService : IOrderItemsService
    {
        private readonly IOrderItemsRepository _orderItemsRepository;

        public OrderItemsService(IOrderItemsRepository orderItemsRepository)
        {
            _orderItemsRepository = orderItemsRepository;

        }

        public async Task AddOrderItem(OrderItemsDto orderItem)
        {
            await _orderItemsRepository.AddOrderItem(orderItem);
        }

        public async Task<IEnumerable<OrderItemsDto>> GetAllOrderItems()
        {
            return await _orderItemsRepository.GetAllOrderItems();
        }

        public async Task<OrderItemsDto> GetOrderItem(int id)
        {
            return await _orderItemsRepository.GetOrderItem(id);
        }

        public async Task UpdateOrderItem(int id, OrderItemsDto updateOrderItemDetails)
        {
            await _orderItemsRepository.UpdateOrderItem(id, updateOrderItemDetails);
        }
    }
}
