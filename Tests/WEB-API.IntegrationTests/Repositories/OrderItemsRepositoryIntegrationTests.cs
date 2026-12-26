using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.IntegrationTests.Repositories
{
    public class OrderItemsRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly OrderItemsRepository _repository;

        public OrderItemsRepositoryIntegrationTests(TestDatabaseFixture database) : base(database)
        {
            _repository = new OrderItemsRepository(RepositoryDbContext, Mapper);
        }

        [Fact]
        public async Task AddOrderItem_ValidItem_SavesRowLinkedToOrder()
        {
            var (order, ring, _) = await InsertOrderWithProducts();

            var created = await _repository.AddOrderItem(order.Id, new OrderItemRequestDto(ring.Id, 3));

            var saved = await ReadFromDatabase<OrderItem>(created.Id);
            Assert.NotNull(saved);
            Assert.Equal(order.Id, saved.OrderId);
            Assert.Equal(ring.Id, saved.ProductId);
            Assert.Equal(3, saved.Quantity);
        }

        [Fact]
        public async Task GetOrderItems_TwoOrders_ReturnsOnlyThatOrdersItems()
        {
            var (order, ring, necklace) = await InsertOrderWithProducts();
            await InsertOrder(order.UserId!.Value, 0m, necklace);

            var result = await _repository.GetOrderItems(order.Id);

            var item = Assert.Single(result);
            Assert.Equal(ring.Id, item.ProductId);
        }

        [Fact]
        public async Task UpdateOrderItem_ExistingItem_ChangesRowInDatabase()
        {
            var (order, _, necklace) = await InsertOrderWithProducts();
            var item = order.OrderItems.Single();

            var wasUpdated = await _repository.UpdateOrderItem(order.Id, item.Id, new OrderItemRequestDto(necklace.Id, 5));

            Assert.True(wasUpdated);
            var updated = await ReadFromDatabase<OrderItem>(item.Id);
            Assert.Equal(necklace.Id, updated?.ProductId);
            Assert.Equal(5, updated?.Quantity);
        }

        [Fact]
        public async Task DeleteOrderItem_ExistingItem_RemovesRowFromDatabase()
        {
            var (order, _, _) = await InsertOrderWithProducts();
            var item = order.OrderItems.Single();

            var wasDeleted = await _repository.DeleteOrderItem(order.Id, item.Id);

            Assert.True(wasDeleted);
            Assert.Null(await ReadFromDatabase<OrderItem>(item.Id));
        }

        // An order containing one ring, plus a necklace product that is not in it.
        private async Task<(Order Order, Product Ring, Product Necklace)> InsertOrderWithProducts()
        {
            var user = await InsertUser();
            var category = await InsertCategory();
            var ring = await InsertProduct(category.Id, "Ring");
            var necklace = await InsertProduct(category.Id, "Necklace");
            var order = await InsertOrder(user.Id, 100m, ring);
            return (order, ring, necklace);
        }
    }
}
