using DTOs;
using Repositories;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoriesRepository _categoriesRepository;

        public ProductService(IProductRepository productRepository, ICategoriesRepository categoriesRepository)
        {
            _productRepository = productRepository;
            _categoriesRepository = categoriesRepository;
        }

        public async Task<PagedResult<ProductsDto>> GetProducts(ProductSearchQuery query) => await _productRepository.GetProducts(query);

        public async Task<ProductsDto?> GetProduct(int id) => await _productRepository.GetProduct(id);

        public async Task<ServiceResult<ProductsDto>> AddProduct(ProductsDto newProduct)
        {
            if (!await _categoriesRepository.CategoryExists(newProduct.CategoryId))
            {
                return ServiceResult<ProductsDto>.Invalid(UnknownCategoryError(newProduct.CategoryId));
            }

            var createdProduct = await _productRepository.AddProduct(newProduct);
            return ServiceResult<ProductsDto>.Success(createdProduct);
        }

        public async Task<ServiceResult> UpdateProduct(int id, ProductsDto updatedProduct)
        {
            if (!await _categoriesRepository.CategoryExists(updatedProduct.CategoryId))
            {
                return ServiceResult.Invalid(UnknownCategoryError(updatedProduct.CategoryId));
            }

            var wasUpdated = await _productRepository.UpdateProduct(id, updatedProduct);
            return wasUpdated ? ServiceResult.Success() : ServiceResult.NotFound();
        }

        public async Task<ServiceResult> DeleteProduct(int id)
        {
            if (await _productRepository.IsInAnyOrder(id))
            {
                return ServiceResult.Conflict("The product is part of an existing order.");
            }

            var wasDeleted = await _productRepository.DeleteProduct(id);
            return wasDeleted ? ServiceResult.Success() : ServiceResult.NotFound();
        }

        private static string UnknownCategoryError(int categoryId) => $"Category {categoryId} does not exist.";
    }
}
