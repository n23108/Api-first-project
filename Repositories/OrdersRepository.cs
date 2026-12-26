using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly ManagementDbContext _dbContext;
        private readonly IMapper _mapper;

        public OrdersRepository(ManagementDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllOrders()
        {
            var orders = await _dbContext.Orders.AsNoTracking().Include(o => o.OrderItems).ToListAsync();
            return _mapper.Map<IEnumerable<OrderResponseDto>>(orders);
        }

        public async Task<OrderResponseDto?> GetOrder(int id)
        {
            var order = await FindOrderWithItems(id);
            return order == null ? null : _mapper.Map<OrderResponseDto>(order);
        }

        public async Task<bool> OrderExists(int id)
        {
            return await _dbContext.Orders.AnyAsync(o => o.Id == id);
        }

        public async Task<OrderResponseDto> AddOrder(OrderRequestDto newOrder, DateOnly date, decimal totalSum)
        {
            var order = _mapper.Map<Order>(newOrder);
            order.Date = date;
            order.TotalSum = totalSum;
            await _dbContext.Orders.AddAsync(order);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<OrderResponseDto>(order);
        }

        public async Task<bool> ReplaceOrder(int id, OrderRequestDto replacement, decimal totalSum)
        {
            var order = await FindOrderWithItems(id);
            if (order == null)
            {
                return false;
            }

            _dbContext.OrderItems.RemoveRange(order.OrderItems);
            order.OrderItems = _mapper.Map<List<OrderItem>>(replacement.OrderItems);
            order.UserId = replacement.UserId;
            order.TotalSum = totalSum;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateTotal(int id, decimal totalSum)
        {
            var order = await _dbContext.Orders.FindAsync(id);
            if (order == null)
            {
                return false;
            }

            order.TotalSum = totalSum;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrder(int id)
        {
            var order = await FindOrderWithItems(id);
            if (order == null)
            {
                return false;
            }

            _dbContext.OrderItems.RemoveRange(order.OrderItems);
            _dbContext.Orders.Remove(order);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private Task<Order?> FindOrderWithItems(int id) =>
            _dbContext.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == id);
    }
}
