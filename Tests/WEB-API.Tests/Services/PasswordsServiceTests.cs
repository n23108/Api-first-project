using Microsoft.Extensions.Configuration;
using Services;
using Xunit;

namespace WEB_API.Tests.Services
{
    public class PasswordsServiceTests
    {
        private readonly PasswordsService _service = new(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordSettings:MinimumScore"] = "3" })
            .Build());

        [Theory]
        [InlineData("")]
        [InlineData("123")]
        public void EvaluatePassword_EmptyOrWeak_IsInvalid(string password)
        {
            var result = _service.EvaluatePassword(password);

            Assert.False(result.IsValid);
        }

        [Fact]
        public void EvaluatePassword_StrongPassword_IsValid()
        {
            var result = _service.EvaluatePassword("Correct-Horse-Battery-Staple-9!");

            Assert.True(result.IsValid);
            Assert.True(result.Score >= 3);
        }
    }
}
