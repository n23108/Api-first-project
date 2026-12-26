using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record OrderItemRequestDto(
        [Range(1, int.MaxValue)] int ProductId,
        [Range(1, int.MaxValue)] int Quantity);

    public record OrderItemResponseDto(int Id, int ProductId, int Quantity);
}
