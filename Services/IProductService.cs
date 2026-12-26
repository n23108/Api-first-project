using DTOs;

namespace Services
{
    public interface IProductService
    {
        Task<PagedResult<ProductsDto>> GetProducts(ProductSearchQuery query);
        Task<ProductsDto?> GetProduct(int id);
        Task<ServiceResult<ProductsDto>> AddProduct(ProductsDto newProduct);
        Task<ServiceResult> UpdateProduct(int id, ProductsDto updatedProduct);
        Task<ServiceResult> DeleteProduct(int id);
    }
}
