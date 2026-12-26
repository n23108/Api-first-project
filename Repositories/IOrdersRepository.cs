using DTOs;

namespace Repositories
{
    public interface IOrdersRepository
    {
        Task<IEnumerable<OrderResponseDto>> GetAllOrders();
        Task<OrderResponseDto?> GetOrder(int id);
        Task<bool> OrderExists(int id);
        Task<OrderResponseDto> AddOrder(OrderRequestDto newOrder, DateOnly date, decimal totalSum);
        Task<bool> ReplaceOrder(int id, OrderRequestDto replacement, decimal totalSum);
        Task<bool> UpdateTotal(int id, decimal totalSum);
        Task<bool> DeleteOrder(int id);
    }
}
