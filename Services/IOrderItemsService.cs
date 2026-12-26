using DTOs;

namespace Services
{
    public interface IOrderItemsService
    {
        Task<ServiceResult<IEnumerable<OrderItemResponseDto>>> GetOrderItems(int orderId);
        Task<OrderItemResponseDto?> GetOrderItem(int orderId, int id);
        Task<ServiceResult<OrderItemResponseDto>> AddOrderItem(int orderId, OrderItemRequestDto newItem);
        Task<ServiceResult> UpdateOrderItem(int orderId, int id, OrderItemRequestDto updatedItem);
        Task<ServiceResult> DeleteOrderItem(int orderId, int id);
    }
}
