using System.Collections.Generic;
using System.Threading.Tasks;
using OrderEntity = Order.ApplicationCore.Entities.Order;

namespace Order.ApplicationCore.Contracts.Repositories
{
    public interface IOrderRepository
    {
        Task<IEnumerable<OrderEntity>> GetAllAsync();
        Task<OrderEntity> GetByIdAsync(int id);
        Task<IEnumerable<OrderEntity>> GetByCustomerIdAsync(int customerId);
        Task<OrderEntity> AddAsync(OrderEntity order);
        Task<OrderEntity> UpdateAsync(OrderEntity order);
        Task<bool> DeleteAsync(int id);
    }
}
