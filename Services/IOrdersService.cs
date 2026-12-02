using DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface IOrdersService
    {
        Task AddOrder(OrdersDto order);
        Task<IEnumerable<OrdersDto>> GetAllOrders();
        Task<OrdersDto> GetOrder(int id);
        Task UpdateOrder(int id, OrdersDto updateOrderDetails);


    }
}