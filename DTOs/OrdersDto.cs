using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public record OrdersDto(
        int Id,
        int UserId,
        DateOnly Date,
        ICollection<OrderItemsDto> OrderItems,
        decimal TotalSum
    );


}
