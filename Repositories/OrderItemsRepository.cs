using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderItemsRepository : IOrderItemsRepository
    {
        private readonly ManagementDbContext _dbContext;
        private readonly IMapper _mapper;

        public OrderItemsRepository(ManagementDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderItemResponseDto>> GetOrderItems(int orderId)
        {
            var items = await _dbContext.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).ToListAsync();
            return _mapper.Map<IEnumerable<OrderItemResponseDto>>(items);
        }

        public async Task<OrderItemResponseDto?> GetOrderItem(int orderId, int id)
        {
            var item = await FindItemInOrder(orderId, id);
            return item == null ? null : _mapper.Map<OrderItemResponseDto>(item);
        }

        public async Task<OrderItemResponseDto> AddOrderItem(int orderId, OrderItemRequestDto newItem)
        {
            var item = _mapper.Map<OrderItem>(newItem);
            item.OrderId = orderId;
            await _dbContext.OrderItems.AddAsync(item);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<OrderItemResponseDto>(item);
        }

        public async Task<bool> UpdateOrderItem(int orderId, int id, OrderItemRequestDto updatedItem)
        {
            var item = await FindItemInOrder(orderId, id);
            if (item == null)
            {
                return false;
            }

            _mapper.Map(updatedItem, item);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderItem(int orderId, int id)
        {
            var item = await FindItemInOrder(orderId, id);
            if (item == null)
            {
                return false;
            }

            _dbContext.OrderItems.Remove(item);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private Task<OrderItem?> FindItemInOrder(int orderId, int id) =>
            _dbContext.OrderItems.FirstOrDefaultAsync(i => i.Id == id && i.OrderId == orderId);
    }
}
