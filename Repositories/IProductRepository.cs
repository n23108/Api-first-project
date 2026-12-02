using DTOs;
namespace Repositories
{
    public interface IProductRepository
    {
        Task AddProduct(ProductsDto product);
        Task<ProductsDto> GetProduct(int id);
        Task<List<ProductsDto>> GetAllProducts(int position, int skip, string? desc, int?[] categoryIds, int minPrice, int maxPrice);
        Task UpdateProduct(int id, ProductsDto updateProductDetails);
    }
}