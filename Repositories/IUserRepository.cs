using DTOs;

namespace Repositories
{
    public interface IUserRepository
    {
        Task<UserResponseDto?> GetUserById(int id);
        Task<UserResponseDto?> GetUserByCredentials(string userName, string password);
        Task<bool> IsUserNameTaken(string userName, int? excludedUserId = null);
        Task<UserResponseDto> AddUser(UserRequestDto newUser);
        Task<bool> UpdateUser(int id, UserRequestDto updatedUser);
    }
}
