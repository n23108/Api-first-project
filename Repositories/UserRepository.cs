using Entities;
using DTOs;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ManagementDbContext _mdc;

        private readonly IMapper _mapper;
        public UserRepository(ManagementDbContext mdc,IMapper mapper)
        {
            _mdc = mdc;
            _mapper = mapper;
        }
        public async Task AddUser(UserRequestDto user)         
        {
            var userExists =_mapper.Map<UserRequestDto, User>(user);
            await _mdc.Users.AddAsync(userExists);
            await _mdc.SaveChangesAsync();
        }

        public async Task<UserResponseDto> GetUser(LoginUser loginUser)
        {
            
            var user = await _mdc.Users.FirstOrDefaultAsync(u => u.UserName == loginUser.UserName && u.Password == loginUser.Password);
            var userDetails = _mapper.Map<User, UserResponseDto>(user);
            return userDetails;
        }

        public async Task UpdateUser(int id, UserRequestDto updateUserDetails)
        {
            var userExists =_mapper.Map<UserRequestDto, User>(updateUserDetails);
            var user = await _mdc.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user != null)
            {
                user.UserName = userExists.UserName;
                user.Password = userExists.Password;
                user.FirstName = userExists.FirstName;
                user.LastName = userExists.LastName;
                await _mdc.SaveChangesAsync();
            }
        }
    }
}

