using DTOs;

namespace Repositories
{
    public interface IOrdersRepository
    {
        Task AddOrder(OrdersDto order);
        Task<IEnumerable<OrdersDto>> GetAllOrders();
        Task<OrdersDto> GetOrder(int id);
        Task UpdateOrder(int id, OrdersDto updateOrderDetails);
    }
}