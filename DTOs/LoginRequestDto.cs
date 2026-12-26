using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record LoginRequestDto(
        [Required] string UserName,
        [Required] string Password);
}
