using DTOs;

namespace Services
{
    public interface IOrdersService
    {
        Task<IEnumerable<OrderResponseDto>> GetAllOrders();
        Task<OrderResponseDto?> GetOrder(int id);
        Task<ServiceResult<OrderResponseDto>> AddOrder(OrderRequestDto newOrder);
        Task<ServiceResult> ReplaceOrder(int id, OrderRequestDto replacement);
        Task<ServiceResult> DeleteOrder(int id);
    }
}
