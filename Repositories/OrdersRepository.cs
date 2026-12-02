using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly ManagementDbContext _mdc;

        private readonly IMapper _mapper;
        public OrdersRepository(ManagementDbContext mdc,IMapper mapper)
        {
            _mdc = mdc;
            _mapper = mapper;
        }
        public async Task AddOrder(OrdersDto order)
        {
            var orderEntity = _mapper.Map<OrdersDto, Order>(order);
            await _mdc.Orders.AddAsync(orderEntity);
            await _mdc.SaveChangesAsync();
        }

        public async Task<OrdersDto> GetOrder(int id)
        {

            var order = await _mdc.Orders.FirstOrDefaultAsync(c => c.Id == id);
            if (order == null)
                throw new ArgumentNullException(nameof(order));
            return _mapper.Map<Order, OrdersDto>(order);
        }
        public async Task<IEnumerable<OrdersDto>> GetAllOrders()
        {
           
            var orders = await _mdc.Orders.ToListAsync();
            if (orders == null)
                throw new ArgumentNullException(nameof(orders));
            return _mapper.Map<IEnumerable<Order>, IEnumerable<OrdersDto>>(orders);
        }
        public async Task UpdateOrder(int id, OrdersDto updateOrderDetails)
        {
            var enOrder=_mapper.Map<OrdersDto, Order>(updateOrderDetails);
            var order = await _mdc.Orders.FirstOrDefaultAsync(c => c.Id == id);
            if (order != null)
            {
                order.UserId = enOrder.UserId;
                order.TotalSum = enOrder.TotalSum;
                order.Date = enOrder.Date;
                await _mdc.SaveChangesAsync();
            }
        }

    }
}
