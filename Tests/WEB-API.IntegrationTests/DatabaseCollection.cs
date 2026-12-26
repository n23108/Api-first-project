using Xunit;

namespace WEB_API.IntegrationTests
{
    // All integration test classes share one test database, so they must not run in parallel.
    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<TestDatabaseFixture>
    {
        public const string Name = "Database";
    }
}
