using DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WEB_API.Controllers;
using Xunit;

namespace WEB_API.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUsersService> _usersServiceMock = new();
        private readonly UsersController _controller;

        private static readonly UserRequestDto ValidRequest = new("nomi", "Str0ng!Pass#2026", "Nomi", "Halperin");
        private static readonly UserResponseDto SavedUser = new(5, "nomi", "Nomi", "Halperin");

        public UsersControllerTests()
        {
            _controller = new UsersController(_usersServiceMock.Object, NullLogger<UsersController>.Instance);
        }

        [Fact]
        public async Task GetById_ExistingUser_ReturnsOkWithUser()
        {
            _usersServiceMock.Setup(s => s.GetUserById(5)).ReturnsAsync(SavedUser);

            var response = await _controller.GetById(5);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(SavedUser, okResult.Value);
        }

        [Fact]
        public async Task GetById_MissingUser_ReturnsNotFound()
        {
            _usersServiceMock.Setup(s => s.GetUserById(99)).ReturnsAsync((UserResponseDto?)null);

            var response = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(response.Result);
        }

        [Fact]
        public async Task Register_ValidUser_ReturnsCreatedWithNewId()
        {
            _usersServiceMock.Setup(s => s.AddUser(ValidRequest)).ReturnsAsync(UserOperationResult.Succeeded(SavedUser));

            var response = await _controller.Register(ValidRequest);

            var createdResult = Assert.IsType<CreatedAtActionResult>(response.Result);
            Assert.Equal(nameof(UsersController.GetById), createdResult.ActionName);
            Assert.Equal(SavedUser.Id, createdResult.RouteValues?["id"]);
            Assert.Equal(SavedUser, createdResult.Value);
        }

        [Fact]
        public async Task Register_WeakPassword_ReturnsBadRequestWithPasswordResult()
        {
            var passwordResult = new PasswordResult { IsValid = false, Score = 0 };
            _usersServiceMock.Setup(s => s.AddUser(ValidRequest)).ReturnsAsync(UserOperationResult.WeakPassword(passwordResult));

            var response = await _controller.Register(ValidRequest);

            var badRequest = Assert.IsType<BadRequestObjectResult>(response.Result);
            Assert.Same(passwordResult, badRequest.Value);
        }

        [Fact]
        public async Task Register_UserNameTaken_ReturnsConflict()
        {
            _usersServiceMock.Setup(s => s.AddUser(ValidRequest)).ReturnsAsync(UserOperationResult.UserNameTaken());

            var response = await _controller.Register(ValidRequest);

            Assert.IsType<ConflictObjectResult>(response.Result);
        }

        [Fact]
        public async Task Login_CorrectCredentials_ReturnsOkWithUser()
        {
            var credentials = new LoginRequestDto("nomi", "Str0ng!Pass#2026");
            _usersServiceMock.Setup(s => s.Login(credentials)).ReturnsAsync(SavedUser);

            var response = await _controller.Login(credentials);

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(SavedUser, okResult.Value);
        }

        [Fact]
        public async Task Login_WrongCredentials_ReturnsUnauthorized()
        {
            var credentials = new LoginRequestDto("nomi", "wrong");
            _usersServiceMock.Setup(s => s.Login(credentials)).ReturnsAsync((UserResponseDto?)null);

            var response = await _controller.Login(credentials);

            Assert.IsType<UnauthorizedResult>(response.Result);
        }

        [Fact]
        public async Task Update_ValidUser_ReturnsNoContent()
        {
            _usersServiceMock.Setup(s => s.UpdateUser(5, ValidRequest)).ReturnsAsync(UserOperationResult.Succeeded());

            var response = await _controller.Update(5, ValidRequest);

            Assert.IsType<NoContentResult>(response);
        }

        [Theory]
        [InlineData(UserOperationStatus.NotFound, typeof(NotFoundResult))]
        [InlineData(UserOperationStatus.WeakPassword, typeof(BadRequestObjectResult))]
        [InlineData(UserOperationStatus.UserNameTaken, typeof(ConflictObjectResult))]
        public async Task Update_Failure_ReturnsMatchingErrorStatus(UserOperationStatus status, Type expectedResultType)
        {
            var failure = new UserOperationResult(status, PasswordResult: new PasswordResult());
            _usersServiceMock.Setup(s => s.UpdateUser(5, ValidRequest)).ReturnsAsync(failure);

            var response = await _controller.Update(5, ValidRequest);

            Assert.IsType(expectedResultType, response);
        }
    }
}
