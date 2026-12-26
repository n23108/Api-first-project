using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record CategoriesDto(int Id, [Required, MaxLength(30)] string Name);
}
