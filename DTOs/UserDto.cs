using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    //The DTOs have no validation attributes: it is recommended to add [Required], [StringLength], [Range] or [EmailAddress] where they fit
    public record UserRequestDto(int Id, string UserName,string Password,string FirstName,string LastName);
    public record UserResponseDto(int Id, string UserName, string FirstName, string LastName);


}
