using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface IProductService
    {
        Task AddProduct(ProductsDto product);
        Task<List<ProductsDto>> GetAllProducts(int position, int skip, string? desc, int?[] categoryIds, int minPrice, int maxPrice);
        Task<ProductsDto> GetProduct(int id);
        Task UpdateProduct(int id, ProductsDto updateProductDetails);
    }
}