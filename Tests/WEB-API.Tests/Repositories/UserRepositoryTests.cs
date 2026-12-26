using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.Tests.Repositories
{
    public class UserRepositoryTests : IDisposable
    {
        private readonly ManagementDbContext _dbContext;
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            _dbContext = InMemoryDatabase.CreateDbContext();
            _repository = new UserRepository(_dbContext, InMemoryDatabase.CreateMapper());
        }

        public void Dispose() => _dbContext.Dispose();

        [Fact]
        public async Task AddUser_ValidUser_ReturnsUserWithNewId()
        {
            var newUser = new UserRequestDto("esty", "Str0ng!Pass#2026", "Esty", "Spiegel");

            var createdUser = await _repository.AddUser(newUser);

            Assert.True(createdUser.Id > 0);
            Assert.Equal(new UserResponseDto(createdUser.Id, "esty", "Esty", "Spiegel"), createdUser);
        }

        [Fact]
        public async Task GetUserById_MissingId_ReturnsNull()
        {
            var result = await _repository.GetUserById(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserByCredentials_WrongPassword_ReturnsNull()
        {
            _dbContext.Users.Add(new User { UserName = "esty", Password = "Str0ng!Pass#2026", FirstName = "Esty", LastName = "Spiegel" });
            await _dbContext.SaveChangesAsync();

            var result = await _repository.GetUserByCredentials("esty", "wrong");

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsFalse()
        {
            var changes = new UserRequestDto("esty", "Str0ng!Pass#2026", "Esty", "Spiegel");

            var wasUpdated = await _repository.UpdateUser(99, changes);

            Assert.False(wasUpdated);
        }
    }
}
