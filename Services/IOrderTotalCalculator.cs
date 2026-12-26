using DTOs;

namespace Services
{
    public interface IOrderTotalCalculator
    {
        // Returns null when any of the items refers to a product that does not exist.
        Task<decimal?> CalculateTotal(IEnumerable<OrderItemRequestDto> items);
    }
}
