using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record ProductsDto(
        int Id,
        [Required, MaxLength(50)] string ProductName,
        [MaxLength(200)] string Description,
        [Range(0, double.MaxValue)] decimal Price,
        [Range(1, int.MaxValue)] int CategoryId);
}
