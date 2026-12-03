using DTOs;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        //The assignment asks all functions to use async/await: mark the method async and await the repository call
        public Task AddProduct(ProductsDto product)
        {
            return _productRepository.AddProduct(product);
        }

        //The assignment asks all functions to use async/await: mark the method async and await the repository call
        public Task<ProductsDto> GetProduct(int id)
        {
            return _productRepository.GetProduct(id);
        }

        public Task<List<ProductsDto>> GetAllProducts(int position, int skip, string? desc, int?[] categoryIds, int minPrice, int maxPrice)
        {
            return _productRepository.GetAllProducts(position, skip, desc, categoryIds,minPrice,maxPrice);
        }

        //The assignment asks all functions to use async/await: mark the method async and await the repository call
        public Task UpdateProduct(int id, ProductsDto updateProductDetails)
        {
            return _productRepository.UpdateProduct(id, updateProductDetails);
        }
    }
}
