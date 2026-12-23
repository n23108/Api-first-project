using AutoMapper;
using Entities;
using DTOs;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//This using isn't used in this file: you can remove it
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ManagementDbContext _mdc;
        private readonly List<Product> _products;
        private readonly IMapper _mapper;
        public ProductRepository(ManagementDbContext mdc, IMapper mapper)
        {
            _mdc = mdc;
            _products = new List<Product>();
            _mapper = mapper;
        }
        public async Task AddProduct(ProductsDto product)
        {
            var productEntity = _mapper.Map<ProductsDto, Product>(product);
            await _mdc.Products.AddAsync(productEntity);
            await _mdc.SaveChangesAsync();
        }

        public async Task<ProductsDto> GetProduct(int id)
        {

            var product = await _mdc.Products.FirstOrDefaultAsync(p => p.Id == id);
            var category = await _mdc.Categories.FirstOrDefaultAsync(c => c.Id == product.CategoryId);
            if (category != null) {
                product.Category = category;
            }
            var productDto = _mapper.Map<Product, ProductsDto>(product);
            return productDto;
        }
        //The assignment asks for a product search with LINQ: filter by description, minimum and maximum price and category ids, page with Skip and Take, and return the total count with CountAsync
        public async Task<List<ProductsDto>> GetAllProducts(int position, int skip, string? desc,
            int?[] categoryIds, int minPrice, int maxPrice)
        {

             var query = _mdc.Products.Where(product =>
             (desc == null ? true : product.Description.Contains(desc))
             && (minPrice == 0 ? true : product.Price >= minPrice)
             && (maxPrice == 0 ? true : product.Price <= maxPrice)
             && (categoryIds.Length == 0 ? true : categoryIds.Contains(product.CategoryId)))
             .OrderBy(product => product.Price);
            List<Product> products = await query.ToListAsync();
            List<ProductsDto> productsDto = _mapper.Map<List<Product>, List<ProductsDto>>(products);
             return productsDto;
        }
        public async Task UpdateProduct(int id, ProductsDto updateProductDetails)
        {
            var product = await _mdc.Products.FirstOrDefaultAsync(p => p.Id == id);
               var productEntity = _mapper.Map(updateProductDetails, product);
               productEntity.Id = id;
                var category = await _mdc.Categories.FirstOrDefaultAsync(c => c.Id == productEntity.CategoryId);
                if (category != null)
                {
                    productEntity.Category = category;
                }
            _mdc.Products.Update(productEntity);
            await _mdc.SaveChangesAsync();
            
        }
    }
}
