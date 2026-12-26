using DTOs;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WEB_API.Controllers;
using Xunit;

namespace WEB_API.Tests.Controllers
{
    public class OrderItemsControllerTests
    {
        private const int OrderId = 1;

        private readonly Mock<IOrderItemsService> _orderItemsServiceMock = new();
        private readonly OrderItemsController _controller;

        private static readonly OrderItemRequestDto Request = new(3, 2);
        private static readonly OrderItemResponseDto SavedItem = new(10, 3, 2);

        public OrderItemsControllerTests()
        {
            _controller = new OrderItemsController(_orderItemsServiceMock.Object);
        }

        [Fact]
        public async Task GetAll_ExistingOrder_ReturnsOkWithItems()
        {
            var items = new List<OrderItemResponseDto> { SavedItem };
            _orderItemsServiceMock.Setup(s => s.GetOrderItems(OrderId))
                .ReturnsAsync(ServiceResult<IEnumerable<OrderItemResponseDto>>.Success(items));

            var response = await _controller.GetAll(OrderId);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(items, okResult.Value);
        }

        [Fact]
        public async Task GetAll_MissingOrder_ReturnsNotFound()
        {
            _orderItemsServiceMock.Setup(s => s.GetOrderItems(99))
                .ReturnsAsync(ServiceResult<IEnumerable<OrderItemResponseDto>>.NotFound());

            var response = await _controller.GetAll(99);

            Assert.Equal(404, StatusCodeOf.Result(response));
        }

        [Fact]
        public async Task GetById_ExistingItem_ReturnsOkWithItem()
        {
            _orderItemsServiceMock.Setup(s => s.GetOrderItem(OrderId, 10)).ReturnsAsync(SavedItem);

            var response = await _controller.GetById(OrderId, 10);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(SavedItem, okResult.Value);
        }

        [Fact]
        public async Task GetById_MissingItem_ReturnsNotFound()
        {
            _orderItemsServiceMock.Setup(s => s.GetOrderItem(OrderId, 99)).ReturnsAsync((OrderItemResponseDto?)null);

            var response = await _controller.GetById(OrderId, 99);

            Assert.IsType<NotFoundResult>(response.Result);
        }

        [Fact]
        public async Task Create_ValidItem_ReturnsCreatedWithOrderAndItemIds()
        {
            _orderItemsServiceMock.Setup(s => s.AddOrderItem(OrderId, Request))
                .ReturnsAsync(ServiceResult<OrderItemResponseDto>.Success(SavedItem));

            var response = await _controller.Create(OrderId, Request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(response.Result);
            Assert.Equal(OrderId, createdResult.RouteValues?["orderId"]);
            Assert.Equal(SavedItem.Id, createdResult.RouteValues?["id"]);
            Assert.Equal(SavedItem, createdResult.Value);
        }

        [Theory]
        [InlineData(ServiceStatus.NotFound, 404)]
        [InlineData(ServiceStatus.Invalid, 400)]
        public async Task Create_Failure_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _orderItemsServiceMock.Setup(s => s.AddOrderItem(OrderId, Request))
                .ReturnsAsync(new ServiceResult<OrderItemResponseDto>(outcome, Error: "error"));

            var response = await _controller.Create(OrderId, Request);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        [InlineData(ServiceStatus.Invalid, 400)]
        public async Task Update_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _orderItemsServiceMock.Setup(s => s.UpdateOrderItem(OrderId, 10, Request)).ReturnsAsync(new ServiceResult(outcome, "error"));

            var response = await _controller.Update(OrderId, 10, Request);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }

        [Theory]
        [InlineData(ServiceStatus.Success, 204)]
        [InlineData(ServiceStatus.NotFound, 404)]
        public async Task Delete_ServiceOutcome_ReturnsMatchingStatus(ServiceStatus outcome, int expectedStatus)
        {
            _orderItemsServiceMock.Setup(s => s.DeleteOrderItem(OrderId, 10)).ReturnsAsync(new ServiceResult(outcome));

            var response = await _controller.Delete(OrderId, 10);

            Assert.Equal(expectedStatus, StatusCodeOf.Result(response));
        }
    }
}
