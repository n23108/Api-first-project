using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WEB_API.Controllers;
using Xunit;

namespace WEB_API.Tests.Controllers
{
    public class PasswordsControllerTests
    {
        private readonly Mock<IPasswordsService> _passwordsServiceMock = new();
        private readonly PasswordsController _controller;

        public PasswordsControllerTests()
        {
            _controller = new PasswordsController(_passwordsServiceMock.Object);
        }

        [Fact]
        public void Evaluate_EmptyPassword_ReturnsBadRequest()
        {
            var response = _controller.Evaluate(string.Empty);

            Assert.IsType<BadRequestResult>(response.Result);
            _passwordsServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void Evaluate_AnyPassword_ReturnsOkWithEvaluation()
        {
            var evaluation = new PasswordResult { IsValid = true, Score = 4 };
            _passwordsServiceMock.Setup(p => p.EvaluatePassword("Str0ng!Pass#2026")).Returns(evaluation);

            var response = _controller.Evaluate("Str0ng!Pass#2026");

            var okResult = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Same(evaluation, okResult.Value);
        }
    }
}
