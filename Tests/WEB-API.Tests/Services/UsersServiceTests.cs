using DTOs;
using Moq;
using Repositories;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class UsersServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IPasswordsService> _passwordsServiceMock = new();
        private readonly UsersService _service;

        private static readonly UserRequestDto Request = new("nomi", "any-password", "Nomi", "Halperin");
        private static readonly PasswordResult StrongPassword = new() { IsValid = true, Score = 4 };
        private static readonly PasswordResult WeakPassword = new() { IsValid = false, Score = 0 };

        public UsersServiceTests()
        {
            _service = new UsersService(_userRepositoryMock.Object, _passwordsServiceMock.Object);
        }

        [Fact]
        public async Task AddUser_WeakPassword_ReturnsWeakPasswordWithoutTouchingRepository()
        {
            _passwordsServiceMock.Setup(p => p.EvaluatePassword(Request.Password)).Returns(WeakPassword);

            var result = await _service.AddUser(Request);

            Assert.Equal(UserOperationStatus.WeakPassword, result.Status);
            Assert.Same(WeakPassword, result.PasswordResult);
            _userRepositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task AddUser_UserNameTaken_ReturnsUserNameTakenWithoutSaving()
        {
            _passwordsServiceMock.Setup(p => p.EvaluatePassword(Request.Password)).Returns(StrongPassword);
            _userRepositoryMock.Setup(r => r.IsUserNameTaken(Request.UserName, null)).ReturnsAsync(true);

            var result = await _service.AddUser(Request);

            Assert.Equal(UserOperationStatus.UserNameTaken, result.Status);
            _userRepositoryMock.Verify(r => r.AddUser(It.IsAny<UserRequestDto>()), Times.Never);
        }

        [Fact]
        public async Task AddUser_ValidUser_SavesAndReturnsCreatedUser()
        {
            var createdUser = new UserResponseDto(5, "nomi", "Nomi", "Halperin");
            _passwordsServiceMock.Setup(p => p.EvaluatePassword(Request.Password)).Returns(StrongPassword);
            _userRepositoryMock.Setup(r => r.IsUserNameTaken(Request.UserName, null)).ReturnsAsync(false);
            _userRepositoryMock.Setup(r => r.AddUser(Request)).ReturnsAsync(createdUser);

            var result = await _service.AddUser(Request);

            Assert.Equal(UserOperationStatus.Success, result.Status);
            Assert.Equal(createdUser, result.User);
        }

        [Fact]
        public async Task UpdateUser_WeakPassword_ReturnsWeakPasswordWithoutUpdating()
        {
            _passwordsServiceMock.Setup(p => p.EvaluatePassword(Request.Password)).Returns(WeakPassword);

            var result = await _service.UpdateUser(5, Request);

            Assert.Equal(UserOperationStatus.WeakPassword, result.Status);
            _userRepositoryMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task UpdateUser_AnyUser_ChecksUserNameExcludingItself()
        {
            _passwordsServiceMock.Setup(p => p.EvaluatePassword(Request.Password)).Returns(StrongPassword);
            _userRepositoryMock.Setup(r => r.UpdateUser(5, Request)).ReturnsAsync(true);

            await _service.UpdateUser(5, Request);

            _userRepositoryMock.Verify(r => r.IsUserNameTaken(Request.UserName, 5), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsNotFound()
        {
            _passwordsServiceMock.Setup(p => p.EvaluatePassword(Request.Password)).Returns(StrongPassword);
            _userRepositoryMock.Setup(r => r.IsUserNameTaken(Request.UserName, 99)).ReturnsAsync(false);
            _userRepositoryMock.Setup(r => r.UpdateUser(99, Request)).ReturnsAsync(false);

            var result = await _service.UpdateUser(99, Request);

            Assert.Equal(UserOperationStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task Login_AnyCredentials_PassesThemToRepository()
        {
            var credentials = new LoginRequestDto("nomi", "secret");

            await _service.Login(credentials);

            _userRepositoryMock.Verify(r => r.GetUserByCredentials("nomi", "secret"), Times.Once);
        }
    }
}
