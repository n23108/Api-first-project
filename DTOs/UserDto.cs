using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record UserRequestDto(
        [Required, MaxLength(50)] string UserName,
        [Required, MaxLength(50)] string Password,
        [Required, MaxLength(50)] string FirstName,
        [Required, MaxLength(50)] string LastName);

    public record UserResponseDto(int Id, string UserName, string FirstName, string LastName);
}
