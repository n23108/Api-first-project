using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.Tests.Repositories
{
    public class OrderItemsRepositoryTests : IDisposable
    {
        private const int OrderId = 1;
        private const int OtherOrderId = 2;

        private readonly ManagementDbContext _dbContext = InMemoryDatabase.CreateDbContext();
        private readonly OrderItemsRepository _repository;

        public OrderItemsRepositoryTests()
        {
            _repository = new OrderItemsRepository(_dbContext, InMemoryDatabase.CreateMapper());
        }

        public void Dispose() => _dbContext.Dispose();

        [Fact]
        public async Task AddOrderItem_ValidItem_SavesItLinkedToTheOrder()
        {
            var created = await _repository.AddOrderItem(OrderId, new OrderItemRequestDto(10, 3));

            var saved = Assert.Single(_dbContext.OrderItems);
            Assert.Equal(OrderId, saved.OrderId);
            Assert.Equal(new OrderItemResponseDto(saved.Id, 10, 3), created);
        }

        [Fact]
        public async Task GetOrderItems_TwoOrders_ReturnsOnlyThatOrdersItems()
        {
            var first = await InsertOrderItem(OrderId, productId: 10, quantity: 1);
            var second = await InsertOrderItem(OrderId, productId: 11, quantity: 2);
            await InsertOrderItem(OtherOrderId, productId: 12, quantity: 3);

            var result = await _repository.GetOrderItems(OrderId);

            Assert.Equal(new[] { new OrderItemResponseDto(first.Id, 10, 1), new OrderItemResponseDto(second.Id, 11, 2) }, result);
        }

        [Fact]
        public async Task GetOrderItem_ExistingItemInOrder_ReturnsIt()
        {
            var item = await InsertOrderItem(OrderId, productId: 10, quantity: 1);

            var result = await _repository.GetOrderItem(OrderId, item.Id);

            Assert.Equal(new OrderItemResponseDto(item.Id, 10, 1), result);
        }

        [Fact]
        public async Task GetOrderItem_ItemOfAnotherOrder_ReturnsNull()
        {
            var item = await InsertOrderItem(OtherOrderId, productId: 10, quantity: 1);

            Assert.Null(await _repository.GetOrderItem(OrderId, item.Id));
        }

        [Fact]
        public async Task UpdateOrderItem_ExistingItem_ChangesProductAndQuantity()
        {
            var item = await InsertOrderItem(OrderId, productId: 10, quantity: 1);

            var wasUpdated = await _repository.UpdateOrderItem(OrderId, item.Id, new OrderItemRequestDto(11, 5));

            Assert.True(wasUpdated);
            var updated = _dbContext.OrderItems.Single();
            Assert.Equal(11, updated.ProductId);
            Assert.Equal(5, updated.Quantity);
            Assert.Equal(OrderId, updated.OrderId);
        }

        [Fact]
        public async Task UpdateOrderItem_ItemOfAnotherOrder_ReturnsFalseAndChangesNothing()
        {
            var item = await InsertOrderItem(OtherOrderId, productId: 10, quantity: 1);

            var wasUpdated = await _repository.UpdateOrderItem(OrderId, item.Id, new OrderItemRequestDto(11, 5));

            Assert.False(wasUpdated);
            Assert.Equal(1, _dbContext.OrderItems.Single().Quantity);
        }

        [Fact]
        public async Task DeleteOrderItem_ExistingItem_RemovesIt()
        {
            var item = await InsertOrderItem(OrderId, productId: 10, quantity: 1);

            Assert.True(await _repository.DeleteOrderItem(OrderId, item.Id));
            Assert.Empty(_dbContext.OrderItems);
        }

        private async Task<OrderItem> InsertOrderItem(int orderId, int productId, int quantity)
        {
            var item = new OrderItem { OrderId = orderId, ProductId = productId, Quantity = quantity };
            _dbContext.OrderItems.Add(item);
            await _dbContext.SaveChangesAsync();
            return item;
        }
    }
}
