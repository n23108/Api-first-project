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
    public class OrderItemsRepository : IOrderItemsRepository
    {
        private readonly ManagementDbContext _mdc;

        private readonly IMapper _mapper;
        public OrderItemsRepository(ManagementDbContext mdc, IMapper mapper)
        {
            _mdc = mdc;
            _mapper = mapper;
        }
        public async Task AddOrderItem(OrderItemsDto orderItem)
        {
            var orderItemEntity = _mapper.Map<OrderItemsDto, OrderItem>(orderItem);
            await _mdc.OrderItems.AddAsync(orderItemEntity);
            await _mdc.SaveChangesAsync();
        }

        public async Task<OrderItemsDto> GetOrderItem(int id)
        {

            var orderItem = await _mdc.OrderItems.FirstOrDefaultAsync(c => c.Id == id);
            if (orderItem == null)
                throw new ArgumentNullException(nameof(orderItem));
            var orderItemDto = _mapper.Map<OrderItem, OrderItemsDto>(orderItem);
            return orderItemDto;
        }
        public async Task<IEnumerable<OrderItemsDto>> GetAllOrderItems()
        {
            var orderItems = await _mdc.OrderItems.ToListAsync();
            if (orderItems == null)
                throw new ArgumentNullException(nameof(orderItems));
            var orderItemsDto = _mapper.Map<IEnumerable<OrderItem>, IEnumerable<OrderItemsDto>>(orderItems);
            return orderItemsDto;
        }
        public async Task UpdateOrderItem(int id, OrderItemsDto updateOrderItemDetails)
        {
            var orderItem = _mapper.Map<OrderItemsDto, OrderItem>(updateOrderItemDetails);
            var existingOrderItem = await _mdc.OrderItems.FirstOrDefaultAsync(c => c.Id == id);
            if (existingOrderItem != null)
            {
                existingOrderItem.ProductId = orderItem.ProductId;
                existingOrderItem.Quantity = orderItem.Quantity;
                await _mdc.SaveChangesAsync();
            }
        }
    }
}
