using DTOs;

namespace Services
{
    public interface IOrderItemsService
    {
        Task AddOrderItem(OrderItemsDto orderItem);
        Task<IEnumerable<OrderItemsDto>> GetAllOrderItems();
        Task<OrderItemsDto> GetOrderItem(int id);
        Task UpdateOrderItem(int id, OrderItemsDto updateOrderItemDetails);
    }
}