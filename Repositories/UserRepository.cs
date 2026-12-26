using AutoMapper;
using DTOs;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ManagementDbContext _dbContext;
        private readonly IMapper _mapper;

        public UserRepository(ManagementDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<UserResponseDto?> GetUserById(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            return user == null ? null : _mapper.Map<UserResponseDto>(user);
        }

        // TODO: passwords are stored in plain text; hash them once the password column is widened.
        public async Task<UserResponseDto?> GetUserByCredentials(string userName, string password)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);
            return user == null ? null : _mapper.Map<UserResponseDto>(user);
        }

        public async Task<bool> IsUserNameTaken(string userName, int? excludedUserId = null)
        {
            return await _dbContext.Users
                .AnyAsync(u => u.UserName == userName && u.Id != excludedUserId);
        }

        public async Task<UserResponseDto> AddUser(UserRequestDto newUser)
        {
            var user = _mapper.Map<User>(newUser);
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<bool> UpdateUser(int id, UserRequestDto updatedUser)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            _mapper.Map(updatedUser, user);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
