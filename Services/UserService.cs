using DTOs;
using Repositories;

namespace Services
{
    public class UsersService : IUsersService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordsService _passwordsService;

        public UsersService(IUserRepository userRepository, IPasswordsService passwordsService)
        {
            _userRepository = userRepository;
            _passwordsService = passwordsService;
        }

        public async Task<UserResponseDto?> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
        }

        public async Task<UserResponseDto?> Login(LoginRequestDto credentials)
        {
            return await _userRepository.GetUserByCredentials(credentials.UserName, credentials.Password);
        }

        public async Task<UserOperationResult> AddUser(UserRequestDto newUser)
        {
            var passwordResult = _passwordsService.EvaluatePassword(newUser.Password);
            if (!passwordResult.IsValid)
            {
                return UserOperationResult.WeakPassword(passwordResult);
            }

            if (await _userRepository.IsUserNameTaken(newUser.UserName))
            {
                return UserOperationResult.UserNameTaken();
            }

            var createdUser = await _userRepository.AddUser(newUser);
            return UserOperationResult.Succeeded(createdUser);
        }

        public async Task<UserOperationResult> UpdateUser(int id, UserRequestDto updatedUser)
        {
            var passwordResult = _passwordsService.EvaluatePassword(updatedUser.Password);
            if (!passwordResult.IsValid)
            {
                return UserOperationResult.WeakPassword(passwordResult);
            }

            if (await _userRepository.IsUserNameTaken(updatedUser.UserName, excludedUserId: id))
            {
                return UserOperationResult.UserNameTaken();
            }

            var wasUpdated = await _userRepository.UpdateUser(id, updatedUser);
            return wasUpdated ? UserOperationResult.Succeeded() : UserOperationResult.NotFound();
        }
    }
}
