using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.IntegrationTests.Repositories
{
    public class OrdersRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly OrdersRepository _repository;
        private static readonly DateOnly OrderDate = new(2026, 12, 7);

        public OrdersRepositoryIntegrationTests(TestDatabaseFixture database) : base(database)
        {
            _repository = new OrdersRepository(RepositoryDbContext, Mapper);
        }

        [Fact]
        public async Task AddOrder_OrderWithItems_SavesOrderAndLinksItemsToIt()
        {
            var user = await InsertUser();
            var category = await InsertCategory();
            var ring = await InsertProduct(category.Id, "Ring");
            var necklace = await InsertProduct(category.Id, "Necklace");
            var request = new OrderRequestDto(user.Id, new List<OrderItemRequestDto> { new(ring.Id, 2), new(necklace.Id, 1) });

            var created = await _repository.AddOrder(request, OrderDate, 250m);

            await using var dbContext = CreateVerificationDbContext();
            var savedOrder = await dbContext.Orders.FindAsync(created.Id);
            Assert.NotNull(savedOrder);
            Assert.Equal(user.Id, savedOrder.UserId);
            Assert.Equal(OrderDate, savedOrder.Date);
            Assert.Equal(250m, savedOrder.TotalSum);
            var savedItems = dbContext.OrderItems.Where(i => i.OrderId == created.Id).OrderBy(i => i.ProductId).ToList();
            Assert.Equal(new int?[] { ring.Id, necklace.Id }, savedItems.Select(i => i.ProductId));
            Assert.Equal(new int?[] { 2, 1 }, savedItems.Select(i => i.Quantity));
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrderWithItsItems()
        {
            var user = await InsertUser();
            var category = await InsertCategory();
            var ring = await InsertProduct(category.Id, "Ring");
            var necklace = await InsertProduct(category.Id, "Necklace");
            var order = await InsertOrder(user.Id, 100m, ring, necklace);

            var result = await _repository.GetOrder(order.Id);

            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
            Assert.Equal(100m, result.TotalSum);
            Assert.Equal(new[] { ring.Id, necklace.Id }, result.OrderItems.Select(i => i.ProductId).OrderBy(id => id));
        }

        [Fact]
        public async Task GetAllOrders_RowsExist_ReturnsAllWithItems()
        {
            var user = await InsertUser();
            var product = await InsertProduct((await InsertCategory()).Id);
            await InsertOrder(user.Id, 100m, product);
            await InsertOrder(user.Id, 200m, product);

            var result = (await _repository.GetAllOrders()).OrderBy(o => o.TotalSum).ToList();

            Assert.Equal(new[] { 100m, 200m }, result.Select(o => o.TotalSum));
            Assert.All(result, order => Assert.Single(order.OrderItems));
        }

        [Fact]
        public async Task ReplaceOrder_ExistingOrder_ReplacesItemsInDatabase()
        {
            var firstUser = await InsertUser("first");
            var secondUser = await InsertUser("second");
            var category = await InsertCategory();
            var ring = await InsertProduct(category.Id, "Ring");
            var necklace = await InsertProduct(category.Id, "Necklace");
            var order = await InsertOrder(firstUser.Id, 100m, ring);
            var replacement = new OrderRequestDto(secondUser.Id, new List<OrderItemRequestDto> { new(necklace.Id, 4) });

            var wasReplaced = await _repository.ReplaceOrder(order.Id, replacement, 400m);

            Assert.True(wasReplaced);
            await using var dbContext = CreateVerificationDbContext();
            var updated = await dbContext.Orders.FindAsync(order.Id);
            Assert.Equal(secondUser.Id, updated?.UserId);
            Assert.Equal(400m, updated?.TotalSum);
            var item = Assert.Single(dbContext.OrderItems);
            Assert.Equal(order.Id, item.OrderId);
            Assert.Equal(necklace.Id, item.ProductId);
            Assert.Equal(4, item.Quantity);
        }

        [Fact]
        public async Task DeleteOrder_ExistingOrder_RemovesOrderAndItemsFromDatabase()
        {
            var user = await InsertUser();
            var product = await InsertProduct((await InsertCategory()).Id);
            var order = await InsertOrder(user.Id, 100m, product);

            var wasDeleted = await _repository.DeleteOrder(order.Id);

            Assert.True(wasDeleted);
            await using var dbContext = CreateVerificationDbContext();
            Assert.Empty(dbContext.Orders);
            Assert.Empty(dbContext.OrderItems);
        }
    }
}
