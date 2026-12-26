using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    // The server sets Date to today and calculates TotalSum from the product prices.
    public record OrderRequestDto(
        [Range(1, int.MaxValue)] int UserId,
        [Required, MinLength(1)] ICollection<OrderItemRequestDto> OrderItems);

    public record OrderResponseDto(
        int Id,
        int UserId,
        DateOnly Date,
        ICollection<OrderItemResponseDto> OrderItems,
        decimal TotalSum);
}
