using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.Tests.Repositories
{
    public class ProductRepositoryTests : IDisposable
    {
        private readonly ManagementDbContext _dbContext = InMemoryDatabase.CreateDbContext();
        private readonly ProductRepository _repository;

        public ProductRepositoryTests()
        {
            _repository = new ProductRepository(_dbContext, InMemoryDatabase.CreateMapper());
        }

        public void Dispose() => _dbContext.Dispose();

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllSortedByPrice()
        {
            await InsertProduct("Diamond ring", 900m);
            await InsertProduct("Silver ring", 50m);
            await InsertProduct("Gold ring", 300m);

            var result = await _repository.GetProducts(new ProductSearchQuery());

            Assert.Equal(new[] { "Silver ring", "Gold ring", "Diamond ring" }, result.Items.Select(p => p.ProductName));
            Assert.Equal(3, result.TotalCount);
        }

        [Fact]
        public async Task GetProducts_SecondPage_ReturnsThatPageAndTotalCount()
        {
            for (var price = 1; price <= 5; price++)
            {
                await InsertProduct($"Product {price}", price);
            }

            var result = await _repository.GetProducts(new ProductSearchQuery { Page = 2, PageSize = 2 });

            Assert.Equal(new[] { "Product 3", "Product 4" }, result.Items.Select(p => p.ProductName));
            Assert.Equal(5, result.TotalCount);
        }

        [Fact]
        public async Task GetProducts_DescriptionFilter_ReturnsOnlyMatching()
        {
            await InsertProduct("Gold ring", 300m, description: "gold ring");
            await InsertProduct("Silver ring", 50m, description: "silver ring");
            await InsertProduct("No description", 70m, description: null);

            var result = await _repository.GetProducts(new ProductSearchQuery { Description = "gold" });

            Assert.Equal("Gold ring", Assert.Single(result.Items).ProductName);
        }

        [Fact]
        public async Task GetProducts_PriceRange_ReturnsOnlyProductsInRange()
        {
            await InsertProduct("Cheap", 10m);
            await InsertProduct("Middle", 100m);
            await InsertProduct("Expensive", 1000m);

            var result = await _repository.GetProducts(new ProductSearchQuery { MinPrice = 50m, MaxPrice = 500m });

            Assert.Equal("Middle", Assert.Single(result.Items).ProductName);
        }

        [Fact]
        public async Task GetProducts_CategoryFilter_ReturnsOnlyThoseCategories()
        {
            await InsertProduct("Ring", 100m, categoryId: 1);
            await InsertProduct("Necklace", 200m, categoryId: 2);
            await InsertProduct("Bracelet", 300m, categoryId: 3);

            var result = await _repository.GetProducts(new ProductSearchQuery { CategoryIds = new[] { 1, 3 } });

            Assert.Equal(new[] { "Ring", "Bracelet" }, result.Items.Select(p => p.ProductName));
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsMappedProduct()
        {
            var product = await InsertProduct("Gold ring", 300m, categoryId: 1, description: "gold");

            var result = await _repository.GetProduct(product.Id);

            Assert.Equal(new ProductsDto(product.Id, "Gold ring", "gold", 300m, 1), result);
        }

        [Fact]
        public async Task GetProduct_MissingId_ReturnsNull()
        {
            Assert.Null(await _repository.GetProduct(99));
        }

        [Fact]
        public async Task GetPrices_SomeIdsUnknown_ReturnsOnlyKnownPrices()
        {
            var ring = await InsertProduct("Ring", 100m);
            var necklace = await InsertProduct("Necklace", 250m);

            var prices = await _repository.GetPrices(new[] { ring.Id, necklace.Id, 99 });

            Assert.Equal(2, prices.Count);
            Assert.Equal(100m, prices[ring.Id]);
            Assert.Equal(250m, prices[necklace.Id]);
        }

        [Fact]
        public async Task AddProduct_ValidProduct_SavesAndReturnsNewId()
        {
            var created = await _repository.AddProduct(new ProductsDto(0, "Gold ring", "gold", 300m, 1));

            var saved = Assert.Single(_dbContext.Products);
            Assert.Equal(new ProductsDto(saved.Id, "Gold ring", "gold", 300m, 1), created);
        }

        [Fact]
        public async Task UpdateProduct_ExistingProduct_ChangesAllFieldsButKeepsId()
        {
            var product = await InsertProduct("Gold ring", 300m, categoryId: 1, description: "gold");

            var wasUpdated = await _repository.UpdateProduct(product.Id, new ProductsDto(999, "Gold necklace", "shiny", 450m, 2));

            Assert.True(wasUpdated);
            var updated = _dbContext.Products.Single();
            Assert.Equal(product.Id, updated.Id);
            Assert.Equal("Gold necklace", updated.ProductName);
            Assert.Equal("shiny", updated.Description);
            Assert.Equal(450m, updated.Price);
            Assert.Equal(2, updated.CategoryId);
        }

        [Fact]
        public async Task UpdateProduct_MissingProduct_ReturnsFalse()
        {
            Assert.False(await _repository.UpdateProduct(99, new ProductsDto(99, "x", "x", 1m, 1)));
        }

        [Fact]
        public async Task DeleteProduct_ExistingProduct_RemovesIt()
        {
            var product = await InsertProduct("Ring", 100m);

            Assert.True(await _repository.DeleteProduct(product.Id));
            Assert.Empty(_dbContext.Products);
        }

        [Fact]
        public async Task IsInAnyOrder_ProductInOrderItem_ReturnsTrue()
        {
            var product = await InsertProduct("Ring", 100m);
            _dbContext.OrderItems.Add(new OrderItem { ProductId = product.Id, Quantity = 1 });
            await _dbContext.SaveChangesAsync();

            Assert.True(await _repository.IsInAnyOrder(product.Id));
        }

        private async Task<Product> InsertProduct(string name, decimal price, int categoryId = 1, string? description = "x")
        {
            var product = new Product { ProductName = name, Price = price, Description = description, CategoryId = categoryId };
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();
            return product;
        }
    }
}
