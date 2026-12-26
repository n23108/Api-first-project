using DTOs;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.IntegrationTests.Repositories
{
    public class UserRepositoryIntegrationTests : DatabaseTestBase
    {
        private readonly UserRepository _repository;

        public UserRepositoryIntegrationTests(TestDatabaseFixture database) : base(database)
        {
            _repository = new UserRepository(RepositoryDbContext, Mapper);
        }

        [Fact]
        public async Task AddUser_ValidUser_SavesRowToDatabase()
        {
            var newUser = new UserRequestDto("nomi", "Str0ng!Pass#2026", "Nomi", "Halperin");

            var createdUser = await _repository.AddUser(newUser);

            var savedRow = await ReadFromDatabase<User>(createdUser.Id);
            Assert.NotNull(savedRow);
            Assert.Equal("nomi", savedRow.UserName);
            Assert.Equal("Str0ng!Pass#2026", savedRow.Password);
            Assert.Equal("Nomi", savedRow.FirstName);
            Assert.Equal("Halperin", savedRow.LastName);
        }

        [Fact]
        public async Task GetUserById_ExistingUser_ReturnsUserDetails()
        {
            var savedUser = await InsertUser();

            var result = await _repository.GetUserById(savedUser.Id);

            Assert.Equal(new UserResponseDto(savedUser.Id, "nomi", "First", "Last"), result);
        }

        [Fact]
        public async Task GetUserByCredentials_CorrectAndWrongPassword_ReturnsUserOnlyForCorrect()
        {
            var savedUser = await InsertUser(password: "Str0ng!Pass#2026");

            var withCorrectPassword = await _repository.GetUserByCredentials("nomi", "Str0ng!Pass#2026");
            var withWrongPassword = await _repository.GetUserByCredentials("nomi", "wrong");

            Assert.Equal(savedUser.Id, withCorrectPassword?.Id);
            Assert.Null(withWrongPassword);
        }

        [Fact]
        public async Task IsUserNameTaken_ExistingUserName_ReturnsTrue()
        {
            await InsertUser(userName: "nomi");

            var isTaken = await _repository.IsUserNameTaken("nomi");

            Assert.True(isTaken);
        }

        [Fact]
        public async Task IsUserNameTaken_OnlyMatchIsExcludedUser_ReturnsFalse()
        {
            var savedUser = await InsertUser(userName: "nomi");

            var isTaken = await _repository.IsUserNameTaken("nomi", excludedUserId: savedUser.Id);

            Assert.False(isTaken);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_ChangesRowInDatabase()
        {
            var savedUser = await InsertUser();
            var changes = new UserRequestDto("nomi2", "N3w!Pass#2026", "Naomi", "Cohen");

            var wasUpdated = await _repository.UpdateUser(savedUser.Id, changes);

            Assert.True(wasUpdated);
            var updatedRow = await ReadFromDatabase<User>(savedUser.Id);
            Assert.NotNull(updatedRow);
            Assert.Equal("nomi2", updatedRow.UserName);
            Assert.Equal("N3w!Pass#2026", updatedRow.Password);
            Assert.Equal("Naomi", updatedRow.FirstName);
            Assert.Equal("Cohen", updatedRow.LastName);
        }

        [Fact]
        public async Task UpdateUser_MissingUser_ReturnsFalseAndChangesNothing()
        {
            var savedUser = await InsertUser(userName: "nomi");
            var changes = new UserRequestDto("someone", "N3w!Pass#2026", "A", "B");

            var wasUpdated = await _repository.UpdateUser(savedUser.Id + 1000, changes);

            Assert.False(wasUpdated);
            var unchangedRow = await ReadFromDatabase<User>(savedUser.Id);
            Assert.Equal("nomi", unchangedRow?.UserName);
        }
    }
}
