using DTOs;
using Repositories;

namespace Services
{
    public class OrdersService : IOrdersService
    {
        private const string UnknownProductError = "The order contains a product that does not exist.";

        private readonly IOrdersRepository _ordersRepository;
        private readonly IUserRepository _userRepository;
        private readonly IOrderTotalCalculator _totalCalculator;
        private readonly TimeProvider _timeProvider;

        public OrdersService(
            IOrdersRepository ordersRepository,
            IUserRepository userRepository,
            IOrderTotalCalculator totalCalculator,
            TimeProvider timeProvider)
        {
            _ordersRepository = ordersRepository;
            _userRepository = userRepository;
            _totalCalculator = totalCalculator;
            _timeProvider = timeProvider;
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllOrders() => await _ordersRepository.GetAllOrders();

        public async Task<OrderResponseDto?> GetOrder(int id) => await _ordersRepository.GetOrder(id);

        public async Task<ServiceResult<OrderResponseDto>> AddOrder(OrderRequestDto newOrder)
        {
            if (await _userRepository.GetUserById(newOrder.UserId) == null)
            {
                return ServiceResult<OrderResponseDto>.Invalid(UnknownUserError(newOrder.UserId));
            }

            var totalSum = await _totalCalculator.CalculateTotal(newOrder.OrderItems);
            if (totalSum == null)
            {
                return ServiceResult<OrderResponseDto>.Invalid(UnknownProductError);
            }

            var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
            var createdOrder = await _ordersRepository.AddOrder(newOrder, today, totalSum.Value);
            return ServiceResult<OrderResponseDto>.Success(createdOrder);
        }

        public async Task<ServiceResult> ReplaceOrder(int id, OrderRequestDto replacement)
        {
            if (!await _ordersRepository.OrderExists(id))
            {
                return ServiceResult.NotFound();
            }

            if (await _userRepository.GetUserById(replacement.UserId) == null)
            {
                return ServiceResult.Invalid(UnknownUserError(replacement.UserId));
            }

            var totalSum = await _totalCalculator.CalculateTotal(replacement.OrderItems);
            if (totalSum == null)
            {
                return ServiceResult.Invalid(UnknownProductError);
            }

            await _ordersRepository.ReplaceOrder(id, replacement, totalSum.Value);
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> DeleteOrder(int id)
        {
            var wasDeleted = await _ordersRepository.DeleteOrder(id);
            return wasDeleted ? ServiceResult.Success() : ServiceResult.NotFound();
        }

        private static string UnknownUserError(int userId) => $"User {userId} does not exist.";
    }
}
