using AutoMapper;
using Entities;
using Repositories;
using Xunit;

namespace WEB_API.IntegrationTests
{
    [Collection(DatabaseCollection.Name)]
    public abstract class DatabaseTestBase : IAsyncLifetime
    {
        private readonly TestDatabaseFixture _database;

        // The DbContext the repository under test uses.
        protected ManagementDbContext RepositoryDbContext { get; }
        protected IMapper Mapper => _database.Mapper;

        protected DatabaseTestBase(TestDatabaseFixture database)
        {
            _database = database;
            RepositoryDbContext = database.CreateDbContext();
        }

        // xUnit creates a new instance per test, so every test starts from empty tables.
        public Task InitializeAsync() => _database.ClearAllTables();

        public async Task DisposeAsync() => await RepositoryDbContext.DisposeAsync();

        // A separate DbContext, so arranging and checking data bypasses the repository and its cached entities.
        protected ManagementDbContext CreateVerificationDbContext() => _database.CreateDbContext();

        protected async Task<TEntity> Insert<TEntity>(TEntity entity) where TEntity : class
        {
            await using var dbContext = CreateVerificationDbContext();
            dbContext.Add(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }

        protected async Task<TEntity?> ReadFromDatabase<TEntity>(int id) where TEntity : class
        {
            await using var dbContext = CreateVerificationDbContext();
            return await dbContext.Set<TEntity>().FindAsync(id);
        }

        protected Task<User> InsertUser(string userName = "nomi", string password = "Str0ng!Pass#2026") =>
            Insert(new User { UserName = userName, Password = password, FirstName = "First", LastName = "Last" });

        protected Task<Category> InsertCategory(string name = "Rings") =>
            Insert(new Category { CategoryName = name });

        protected Task<Product> InsertProduct(int categoryId, string name = "Gold ring", decimal price = 100m, string description = "gold") =>
            Insert(new Product { ProductName = name, CategoryId = categoryId, Price = price, Description = description });

        protected Task<Order> InsertOrder(int userId, decimal totalSum, params Product[] products) =>
            Insert(new Order
            {
                UserId = userId,
                TotalSum = totalSum,
                Date = new DateOnly(2026, 12, 1),
                OrderItems = products.Select(p => new OrderItem { ProductId = p.Id, Quantity = 1 }).ToList()
            });
    }
}
