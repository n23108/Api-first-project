using DTOs;
using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        Task AddUser(UserRequestDto user);
        Task<UserResponseDto> GetUser(LoginUser loginUser);
        Task UpdateUser(int id, UserRequestDto updateUserDetails);
    }
}