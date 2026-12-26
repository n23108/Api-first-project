using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace WEB_API.IntegrationTests
{
    public class TestDatabaseFixture : IDisposable
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=management_tests;Trusted_Connection=True;TrustServerCertificate=True;";

        public IMapper Mapper { get; } =
            new MapperConfiguration(config => config.AddProfile<WEB_API.Mapper>()).CreateMapper();

        public TestDatabaseFixture()
        {
            using var dbContext = CreateDbContext();
            dbContext.Database.EnsureDeleted();
            dbContext.Database.EnsureCreated();
        }

        public ManagementDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ManagementDbContext>()
                .UseSqlServer(ConnectionString)
                .Options;
            return new ManagementDbContext(options);
        }

        public async Task ClearAllTables()
        {
            await using var dbContext = CreateDbContext();
            await dbContext.OrderItems.ExecuteDeleteAsync();
            await dbContext.Orders.ExecuteDeleteAsync();
            await dbContext.Products.ExecuteDeleteAsync();
            await dbContext.Categories.ExecuteDeleteAsync();
            await dbContext.Users.ExecuteDeleteAsync();
        }

        public void Dispose()
        {
            using var dbContext = CreateDbContext();
            dbContext.Database.EnsureDeleted();
        }
    }
}
