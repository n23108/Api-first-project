using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    // Maps service outcomes to HTTP responses the same way in every controller.
    public static class ServiceResultExtensions
    {
        public static IActionResult ToNoContentResult(this ControllerBase controller, ServiceResult result) =>
            result.Status == ServiceStatus.Success
                ? controller.NoContent()
                : controller.ToErrorResult(result.Status, result.Error);

        public static ActionResult ToErrorResult(this ControllerBase controller, ServiceStatus status, string? error) => status switch
        {
            ServiceStatus.NotFound => controller.NotFound(),
            ServiceStatus.Invalid => controller.Problem(detail: error, statusCode: StatusCodes.Status400BadRequest),
            ServiceStatus.Conflict => controller.Problem(detail: error, statusCode: StatusCodes.Status409Conflict),
            _ => throw new InvalidOperationException($"{status} is not an error status.")
        };
    }
}
