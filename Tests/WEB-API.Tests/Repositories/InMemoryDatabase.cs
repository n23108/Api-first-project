using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace WEB_API.Tests.Repositories
{
    internal static class InMemoryDatabase
    {
        // A uniquely named in-memory database per call keeps the tests independent.
        public static ManagementDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<ManagementDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ManagementDbContext(options);
        }

        public static IMapper CreateMapper() =>
            new MapperConfiguration(config => config.AddProfile<WEB_API.Mapper>()).CreateMapper();
    }
}
