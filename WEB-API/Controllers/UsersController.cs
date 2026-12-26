using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WEB_API.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUsersService usersService, ILogger<UsersController> logger)
        {
            _usersService = usersService;
            _logger = logger;
        }

        // GET api/users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetById(int id)
        {
            var user = await _usersService.GetUserById(id);
            return user == null ? NotFound() : Ok(user);
        }

        // POST api/users
        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> Register([FromBody] UserRequestDto newUser)
        {
            var result = await _usersService.AddUser(newUser);
            return result.Status switch
            {
                UserOperationStatus.Success => CreatedAtAction(nameof(GetById), new { id = result.User!.Id }, result.User),
                _ => ToErrorResponse(result)
            };
        }

        // POST api/users/login
        [HttpPost("login")]
        public async Task<ActionResult<UserResponseDto>> Login([FromBody] LoginRequestDto credentials)
        {
            var user = await _usersService.Login(credentials);
            if (user == null)
            {
                _logger.LogWarning("Failed login attempt for user {UserName}", credentials.UserName);
                return Unauthorized();
            }

            _logger.LogInformation("User {UserName} logged in", user.UserName);
            return Ok(user);
        }

        // PUT api/users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserRequestDto updatedUser)
        {
            var result = await _usersService.UpdateUser(id, updatedUser);
            return result.Status == UserOperationStatus.Success ? NoContent() : ToErrorResponse(result);
        }

        private ActionResult ToErrorResponse(UserOperationResult result) => result.Status switch
        {
            UserOperationStatus.NotFound => NotFound(),
            UserOperationStatus.WeakPassword => BadRequest(result.PasswordResult),
            UserOperationStatus.UserNameTaken => Conflict("User name is already taken."),
            _ => throw new InvalidOperationException($"Unexpected status {result.Status}.")
        };
    }
}
