using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public record UserRequestDto(int Id, string UserName,string Password,string FirstName,string LastName);
    public record UserResponseDto(int Id, string UserName, string FirstName, string LastName);


}
