using Microsoft.AspNetCore.Mvc;
using Zxcvbn;
namespace WEB_API.Controllers
{
    //fix: A controller class name ends with Controller and is written in PascalCase. The address stays api/passwords (routes ignore case).
    //fix: The file is renamed to PasswordsController.cs, so it matches the class
    //Why isn't the password service used through its interface here? The controller should take IPasswordsService in its constructor (hw04-password-service-used)
    public class PasswordsController : Controller
    {
        [Route("api/[controller]")]
        [HttpPost]
        public ActionResult Post([FromBody] string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return BadRequest();
            }

            var result = Core.EvaluatePassword(password);
            int score = result.Score;
            //The assignment asks the strength parameter to be kept in appsettings and read with IConfiguration, not written as a number in the code
            if (score < 2)
            {
                return Ok(new
                {
                    isValid = false,
                    score = score,
                    message = "הסיסמה חלשה מדי (פחות מ-2)"
                });
            }
            return Ok(new
            {
                isValid = true,
                score = score,
                message = "הסיסמה חזקה מספיק"
            });



        }
    }
}

