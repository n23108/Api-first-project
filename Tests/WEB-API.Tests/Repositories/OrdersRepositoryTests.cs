using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.Tests.Repositories
{
    public class OrdersRepositoryTests : IDisposable
    {
        private readonly ManagementDbContext _dbContext = InMemoryDatabase.CreateDbContext();
        private readonly OrdersRepository _repository;
        private static readonly DateOnly OrderDate = new(2026, 12, 1);

        public OrdersRepositoryTests()
        {
            _repository = new OrdersRepository(_dbContext, InMemoryDatabase.CreateMapper());
        }

        public void Dispose() => _dbContext.Dispose();

        [Fact]
        public async Task AddOrder_OrderWithItems_SavesOrderItemsDateAndTotal()
        {
            var request = new OrderRequestDto(1, new List<OrderItemRequestDto> { new(10, 2), new(11, 1) });

            var created = await _repository.AddOrder(request, OrderDate, 250m);

            var savedOrder = Assert.Single(_dbContext.Orders);
            Assert.Equal(1, savedOrder.UserId);
            Assert.Equal(OrderDate, savedOrder.Date);
            Assert.Equal(250m, savedOrder.TotalSum);
            Assert.Equal(2, _dbContext.OrderItems.Count(i => i.OrderId == savedOrder.Id));
            Assert.Equal(savedOrder.Id, created.Id);
            Assert.Equal(2, created.OrderItems.Count);
        }

        [Fact]
        public async Task GetAllOrders_OrdersExist_ReturnsAllWithTheirItems()
        {
            await InsertOrder(totalSum: 100m, productIds: new[] { 10 });
            await InsertOrder(totalSum: 200m, productIds: new[] { 11, 12 });

            var result = (await _repository.GetAllOrders()).OrderBy(o => o.TotalSum).ToList();

            Assert.Equal(new[] { 100m, 200m }, result.Select(o => o.TotalSum));
            Assert.Equal(new[] { 1, 2 }, result.Select(o => o.OrderItems.Count));
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrderWithItems()
        {
            var order = await InsertOrder(totalSum: 100m, productIds: new[] { 10, 11 });

            var result = await _repository.GetOrder(order.Id);

            Assert.NotNull(result);
            Assert.Equal(order.Id, result.Id);
            Assert.Equal(OrderDate, result.Date);
            Assert.Equal(100m, result.TotalSum);
            Assert.Equal(new[] { 10, 11 }, result.OrderItems.Select(i => i.ProductId).OrderBy(id => id));
        }

        [Fact]
        public async Task GetOrder_MissingId_ReturnsNull()
        {
            Assert.Null(await _repository.GetOrder(99));
        }

        [Fact]
        public async Task ReplaceOrder_ExistingOrder_ReplacesUserItemsAndTotalButKeepsDate()
        {
            var order = await InsertOrder(totalSum: 100m, productIds: new[] { 10, 11 });
            var replacement = new OrderRequestDto(2, new List<OrderItemRequestDto> { new(12, 5) });

            var wasReplaced = await _repository.ReplaceOrder(order.Id, replacement, 500m);

            Assert.True(wasReplaced);
            var updated = _dbContext.Orders.Single();
            Assert.Equal(2, updated.UserId);
            Assert.Equal(500m, updated.TotalSum);
            Assert.Equal(OrderDate, updated.Date);
            var item = Assert.Single(_dbContext.OrderItems);
            Assert.Equal(12, item.ProductId);
            Assert.Equal(5, item.Quantity);
        }

        [Fact]
        public async Task ReplaceOrder_MissingOrder_ReturnsFalse()
        {
            var replacement = new OrderRequestDto(2, new List<OrderItemRequestDto> { new(12, 5) });

            Assert.False(await _repository.ReplaceOrder(99, replacement, 500m));
        }

        [Fact]
        public async Task UpdateTotal_ExistingOrder_ChangesOnlyTotal()
        {
            var order = await InsertOrder(totalSum: 100m, productIds: new[] { 10 });

            Assert.True(await _repository.UpdateTotal(order.Id, 300m));
            Assert.Equal(300m, _dbContext.Orders.Single().TotalSum);
        }

        [Fact]
        public async Task DeleteOrder_ExistingOrder_RemovesOrderAndItsItems()
        {
            var order = await InsertOrder(totalSum: 100m, productIds: new[] { 10, 11 });

            Assert.True(await _repository.DeleteOrder(order.Id));
            Assert.Empty(_dbContext.Orders);
            Assert.Empty(_dbContext.OrderItems);
        }

        private async Task<Order> InsertOrder(decimal totalSum, int[] productIds)
        {
            var order = new Order
            {
                UserId = 1,
                TotalSum = totalSum,
                Date = OrderDate,
                OrderItems = productIds.Select(id => new OrderItem { ProductId = id, Quantity = 1 }).ToList()
            };
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }
    }
}
