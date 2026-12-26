using DTOs;

namespace Repositories
{
    public interface IProductRepository
    {
        Task<PagedResult<ProductsDto>> GetProducts(ProductSearchQuery query);
        Task<ProductsDto?> GetProduct(int id);
        Task<IReadOnlyDictionary<int, decimal>> GetPrices(IEnumerable<int> productIds);
        Task<bool> IsInAnyOrder(int id);
        Task<ProductsDto> AddProduct(ProductsDto newProduct);
        Task<bool> UpdateProduct(int id, ProductsDto updatedProduct);
        Task<bool> DeleteProduct(int id);
    }
}
