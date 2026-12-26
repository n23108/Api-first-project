using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/passwords")]
    [ApiController]
    public class PasswordsController : ControllerBase
    {
        private readonly IPasswordsService _passwordsService;

        public PasswordsController(IPasswordsService passwordsService)
        {
            _passwordsService = passwordsService;
        }

        // POST api/passwords
        [HttpPost]
        public ActionResult<PasswordResult> Evaluate([FromBody] string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return BadRequest();
            }

            return Ok(_passwordsService.EvaluatePassword(password));
        }
    }
}
