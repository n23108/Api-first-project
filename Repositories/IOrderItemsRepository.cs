using DTOs;

namespace Repositories
{
    // Order items are a sub-resource: every operation is scoped to one order.
    public interface IOrderItemsRepository
    {
        Task<IEnumerable<OrderItemResponseDto>> GetOrderItems(int orderId);
        Task<OrderItemResponseDto?> GetOrderItem(int orderId, int id);
        Task<OrderItemResponseDto> AddOrderItem(int orderId, OrderItemRequestDto newItem);
        Task<bool> UpdateOrderItem(int orderId, int id, OrderItemRequestDto updatedItem);
        Task<bool> DeleteOrderItem(int orderId, int id);
    }
}
