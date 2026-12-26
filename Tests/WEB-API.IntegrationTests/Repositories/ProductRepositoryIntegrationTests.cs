using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.IntegrationTests.Repositories
{
    public class ProductRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly ProductRepository _repository;

        public ProductRepositoryIntegrationTests(TestDatabaseFixture database) : base(database)
        {
            _repository = new ProductRepository(RepositoryDbContext, Mapper);
        }

        [Fact]
        public async Task AddProduct_ValidProduct_SavesRowToDatabase()
        {
            var category = await InsertCategory();

            var created = await _repository.AddProduct(new ProductsDto(0, "Gold ring", "gold", 300m, category.Id));

            var saved = await ReadFromDatabase<Product>(created.Id);
            Assert.NotNull(saved);
            Assert.Equal("Gold ring", saved.ProductName);
            Assert.Equal("gold", saved.Description);
            Assert.Equal(300m, saved.Price);
            Assert.Equal(category.Id, saved.CategoryId);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsMappedProduct()
        {
            var category = await InsertCategory();
            var product = await InsertProduct(category.Id, "Gold ring", 300m, "gold");

            var result = await _repository.GetProduct(product.Id);

            Assert.Equal(new ProductsDto(product.Id, "Gold ring", "gold", 300m, category.Id), result);
        }

        [Fact]
        public async Task GetProducts_SecondPage_ReturnsThatPageSortedByPriceWithTotalCount()
        {
            var category = await InsertCategory();
            for (var price = 1; price <= 5; price++)
            {
                await InsertProduct(category.Id, $"Product {price}", price);
            }

            var result = await _repository.GetProducts(new ProductSearchQuery { Page = 2, PageSize = 2 });

            Assert.Equal(new[] { "Product 3", "Product 4" }, result.Items.Select(p => p.ProductName));
            Assert.Equal(5, result.TotalCount);
        }

        [Fact]
        public async Task GetProducts_AllFiltersTogether_ReturnsOnlyMatchingProducts()
        {
            var rings = await InsertCategory("Rings");
            var necklaces = await InsertCategory("Necklaces");
            await InsertProduct(rings.Id, "Match", 200m, "gold ring");
            await InsertProduct(rings.Id, "Wrong description", 200m, "silver ring");
            await InsertProduct(rings.Id, "Too expensive", 2000m, "gold ring");
            await InsertProduct(necklaces.Id, "Wrong category", 200m, "gold necklace");

            var result = await _repository.GetProducts(new ProductSearchQuery
            {
                Description = "gold",
                CategoryIds = new[] { rings.Id },
                MinPrice = 100m,
                MaxPrice = 500m
            });

            Assert.Equal("Match", Assert.Single(result.Items).ProductName);
            Assert.Equal(1, result.TotalCount);
        }

        [Fact]
        public async Task GetPrices_KnownProducts_ReturnsTheirPrices()
        {
            var category = await InsertCategory();
            var ring = await InsertProduct(category.Id, "Ring", 100m);
            var necklace = await InsertProduct(category.Id, "Necklace", 250m);

            var prices = await _repository.GetPrices(new[] { ring.Id, necklace.Id });

            Assert.Equal(100m, prices[ring.Id]);
            Assert.Equal(250m, prices[necklace.Id]);
        }

        [Fact]
        public async Task UpdateProduct_ExistingProduct_ChangesRowInDatabase()
        {
            var rings = await InsertCategory("Rings");
            var necklaces = await InsertCategory("Necklaces");
            var product = await InsertProduct(rings.Id, "Gold ring", 300m, "gold");

            var wasUpdated = await _repository.UpdateProduct(product.Id, new ProductsDto(product.Id, "Gold necklace", "shiny", 450m, necklaces.Id));

            Assert.True(wasUpdated);
            var updated = await ReadFromDatabase<Product>(product.Id);
            Assert.NotNull(updated);
            Assert.Equal("Gold necklace", updated.ProductName);
            Assert.Equal("shiny", updated.Description);
            Assert.Equal(450m, updated.Price);
            Assert.Equal(necklaces.Id, updated.CategoryId);
        }

        [Fact]
        public async Task IsInAnyOrder_ProductInAnOrder_ReturnsTrue()
        {
            var user = await InsertUser();
            var product = await InsertProduct((await InsertCategory()).Id);
            await InsertOrder(user.Id, 100m, product);

            Assert.True(await _repository.IsInAnyOrder(product.Id));
        }

        [Fact]
        public async Task DeleteProduct_ProductInNoOrder_RemovesRowFromDatabase()
        {
            var product = await InsertProduct((await InsertCategory()).Id);

            var wasDeleted = await _repository.DeleteProduct(product.Id);

            Assert.True(wasDeleted);
            Assert.Null(await ReadFromDatabase<Product>(product.Id));
        }
    }
}
