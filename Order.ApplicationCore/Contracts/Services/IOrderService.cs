using System.Collections.Generic;
using System.Threading.Tasks;
using OrderEntity = Order.ApplicationCore.Entities.Order;

namespace Order.ApplicationCore.Contracts.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderEntity>> GetAllOrdersAsync();
        Task<OrderEntity> GetOrderByIdAsync(int id);
        Task<IEnumerable<OrderEntity>> GetOrdersByCustomerIdAsync(int customerId);
        Task<OrderEntity> CreateOrderAsync(OrderEntity order);
        Task<OrderEntity> UpdateOrderAsync(OrderEntity order);
        Task<bool> DeleteOrderAsync(int id);
    }
}
