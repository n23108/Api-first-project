using DTOs;

namespace Services
{
    public interface IUsersService
    {
        Task<UserResponseDto?> GetUserById(int id);
        Task<UserResponseDto?> Login(LoginRequestDto credentials);
        Task<UserOperationResult> AddUser(UserRequestDto newUser);
        Task<UserOperationResult> UpdateUser(int id, UserRequestDto updatedUser);
    }
}
