using Entities;
using DTOs;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Services
{
    
        public class UsersService : IUsersService
        {
            IUserRepository _userRepository;
            public   UsersService(IUserRepository userRepository)
            {
                this._userRepository = userRepository;
            }


            public async Task AddUser(UserRequestDto user)
            {
                 await _userRepository.AddUser(user);
            }

            public async Task<UserResponseDto> GetUser(LoginUser loginUser)
            {

                return await _userRepository.GetUser(loginUser);
            }

            public async Task UpdateUser(int id, UserRequestDto updateUserDetails)
            {
                await _userRepository.UpdateUser(id, updateUserDetails);
            }
        }
    }


