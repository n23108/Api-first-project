using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WEB_API.Tests.Controllers
{
    internal static class StatusCodeOf
    {
        // NotFound(), NoContent() and Problem(...) all report their HTTP status the same way.
        public static int? Result(IActionResult? result) => (result as IStatusCodeActionResult)?.StatusCode;

        public static int? Result<T>(ActionResult<T> response) => Result(response.Result);
    }
}
