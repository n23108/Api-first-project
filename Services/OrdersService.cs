using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories;
using Entities;
using DTOs;

using Microsoft.EntityFrameworkCore;
namespace Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _ordersRepository;

        public OrdersService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;
        }

        public async Task AddOrder(OrdersDto order)
        {
            await _ordersRepository.AddOrder(order);
        }

        public async Task<IEnumerable<OrdersDto>> GetAllOrders()
        {
            return await _ordersRepository.GetAllOrders();
        }
        public async Task<OrdersDto> GetOrder(int id)
        {
            return await _ordersRepository.GetOrder(id);
        }
        public async Task UpdateOrder(int id, OrdersDto updateOrderDetails)
        {
            await _ordersRepository.UpdateOrder(id, updateOrderDetails);
        }
    }
}
