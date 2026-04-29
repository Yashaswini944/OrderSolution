using Order.ApplicationCore.Contracts.Repositories;
using Order.ApplicationCore.Contracts.Services;
using OrderEntity = Order.ApplicationCore.Entities.Order;

namespace Order.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderDetailRepository _detailRepo;

        public OrderService(IOrderRepository orderRepo, IOrderDetailRepository detailRepo)
        {
            _orderRepo = orderRepo;
            _detailRepo = detailRepo;
        }

        public Task<IEnumerable<OrderEntity>> GetAllOrdersAsync()
            => _orderRepo.GetAllAsync();

        public Task<OrderEntity> GetOrderByIdAsync(int id)
            => _orderRepo.GetByIdAsync(id);

        public Task<IEnumerable<OrderEntity>> GetOrdersByCustomerIdAsync(int customerId)
            => _orderRepo.GetByCustomerIdAsync(customerId);

        public async Task<OrderEntity> CreateOrderAsync(OrderEntity order)
        {
            var created = await _orderRepo.AddAsync(order);
            return created;
        }

        public async Task<OrderEntity> UpdateOrderAsync(OrderEntity order)
        {
            var updated = await _orderRepo.UpdateAsync(order);
            return updated;
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            await _detailRepo.DeleteByOrderIdAsync(id);
            return await _orderRepo.DeleteAsync(id);
        }
    }
}
