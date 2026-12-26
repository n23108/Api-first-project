using DTOs;
using Repositories;

namespace Services
{
    // The total is always calculated on the server, so a client cannot choose its own price.
    public class OrderTotalCalculator : IOrderTotalCalculator
    {
        private readonly IProductRepository _productRepository;

        public OrderTotalCalculator(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<decimal?> CalculateTotal(IEnumerable<OrderItemRequestDto> items)
        {
            var itemList = items.ToList();
            var prices = await _productRepository.GetPrices(itemList.Select(i => i.ProductId));

            if (itemList.Any(i => !prices.ContainsKey(i.ProductId)))
            {
                return null;
            }
            return itemList.Sum(i => prices[i.ProductId] * i.Quantity);
        }
    }
}
