using DTOs;
using Repositories;

namespace Services
{
    // Every change to an order's items recalculates that order's total.
    public class OrderItemsService : IOrderItemsService
    {
        private const string UnknownProductError = "The product does not exist.";

        private readonly IOrderItemsRepository _orderItemsRepository;
        private readonly IOrdersRepository _ordersRepository;
        private readonly IOrderTotalCalculator _totalCalculator;

        public OrderItemsService(
            IOrderItemsRepository orderItemsRepository,
            IOrdersRepository ordersRepository,
            IOrderTotalCalculator totalCalculator)
        {
            _orderItemsRepository = orderItemsRepository;
            _ordersRepository = ordersRepository;
            _totalCalculator = totalCalculator;
        }

        public async Task<ServiceResult<IEnumerable<OrderItemResponseDto>>> GetOrderItems(int orderId)
        {
            if (!await _ordersRepository.OrderExists(orderId))
            {
                return ServiceResult<IEnumerable<OrderItemResponseDto>>.NotFound();
            }

            var items = await _orderItemsRepository.GetOrderItems(orderId);
            return ServiceResult<IEnumerable<OrderItemResponseDto>>.Success(items);
        }

        public async Task<OrderItemResponseDto?> GetOrderItem(int orderId, int id) => await _orderItemsRepository.GetOrderItem(orderId, id);

        public async Task<ServiceResult<OrderItemResponseDto>> AddOrderItem(int orderId, OrderItemRequestDto newItem)
        {
            if (!await _ordersRepository.OrderExists(orderId))
            {
                return ServiceResult<OrderItemResponseDto>.NotFound();
            }
            if (!await ProductExists(newItem))
            {
                return ServiceResult<OrderItemResponseDto>.Invalid(UnknownProductError);
            }

            var createdItem = await _orderItemsRepository.AddOrderItem(orderId, newItem);
            await RecalculateOrderTotal(orderId);
            return ServiceResult<OrderItemResponseDto>.Success(createdItem);
        }

        public async Task<ServiceResult> UpdateOrderItem(int orderId, int id, OrderItemRequestDto updatedItem)
        {
            if (!await ProductExists(updatedItem))
            {
                return ServiceResult.Invalid(UnknownProductError);
            }
            if (!await _orderItemsRepository.UpdateOrderItem(orderId, id, updatedItem))
            {
                return ServiceResult.NotFound();
            }

            await RecalculateOrderTotal(orderId);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteOrderItem(int orderId, int id)
        {
            if (!await _orderItemsRepository.DeleteOrderItem(orderId, id))
            {
                return ServiceResult.NotFound();
            }

            await RecalculateOrderTotal(orderId);
            return ServiceResult.Success();
        }

        private async Task<bool> ProductExists(OrderItemRequestDto item) =>
            await _totalCalculator.CalculateTotal(new[] { item }) != null;

        private async Task RecalculateOrderTotal(int orderId)
        {
            var items = await _orderItemsRepository.GetOrderItems(orderId);
            var totalSum = await _totalCalculator.CalculateTotal(items.Select(i => new OrderItemRequestDto(i.ProductId, i.Quantity)));
            await _ordersRepository.UpdateTotal(orderId, totalSum ?? 0m);
        }
    }
}
