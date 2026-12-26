using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ManagementDbContext _dbContext;
        private readonly IMapper _mapper;

        public ProductRepository(ManagementDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<PagedResult<ProductsDto>> GetProducts(ProductSearchQuery query)
        {
            var matchingProducts = ApplyFilters(_dbContext.Products.AsNoTracking(), query);

            var totalCount = await matchingProducts.CountAsync();
            var page = await matchingProducts
                .OrderBy(p => p.Price)
                .ThenBy(p => p.Id)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<ProductsDto>(_mapper.Map<IEnumerable<ProductsDto>>(page), totalCount);
        }

        public async Task<ProductsDto?> GetProduct(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);
            return product == null ? null : _mapper.Map<ProductsDto>(product);
        }

        public async Task<IReadOnlyDictionary<int, decimal>> GetPrices(IEnumerable<int> productIds)
        {
            var ids = productIds.Distinct().ToList();
            return await _dbContext.Products
                .Where(p => ids.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.Price ?? 0m);
        }

        public async Task<bool> IsInAnyOrder(int id)
        {
            return await _dbContext.OrderItems.AnyAsync(i => i.ProductId == id);
        }

        public async Task<ProductsDto> AddProduct(ProductsDto newProduct)
        {
            var product = _mapper.Map<Product>(newProduct);
            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<ProductsDto>(product);
        }

        public async Task<bool> UpdateProduct(int id, ProductsDto updatedProduct)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            _mapper.Map(updatedProduct, product);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var product = await _dbContext.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private static IQueryable<Product> ApplyFilters(IQueryable<Product> products, ProductSearchQuery query)
        {
            if (!string.IsNullOrWhiteSpace(query.Description))
            {
                products = products.Where(p => p.Description != null && p.Description.Contains(query.Description));
            }
            if (query.MinPrice.HasValue)
            {
                products = products.Where(p => p.Price >= query.MinPrice);
            }
            if (query.MaxPrice.HasValue)
            {
                products = products.Where(p => p.Price <= query.MaxPrice);
            }
            if (query.CategoryIds.Length > 0)
            {
                products = products.Where(p => p.CategoryId.HasValue && query.CategoryIds.Contains(p.CategoryId.Value));
            }
            return products;
        }
    }
}
