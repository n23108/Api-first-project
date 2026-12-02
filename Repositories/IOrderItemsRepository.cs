using DTOs;

namespace Repositories
{
    public interface IOrderItemsRepository
    {
        Task AddOrderItem(OrderItemsDto orderItem);
        Task<IEnumerable<OrderItemsDto>> GetAllOrderItems();
        Task<OrderItemsDto> GetOrderItem(int id);
        Task UpdateOrderItem(int id, OrderItemsDto updateOrderItemDetails);
    }
}