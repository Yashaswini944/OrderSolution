using System.Collections.Generic;
using System.Threading.Tasks;
using OrderDetailEntity = Order.ApplicationCore.Entities.OrderDetail;

namespace Order.ApplicationCore.Contracts.Repositories
{
    public interface IOrderDetailRepository
    {
        Task<IEnumerable<OrderDetailEntity>> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<OrderDetailEntity>> AddRangeAsync(IEnumerable<OrderDetailEntity> details);
        Task<bool> DeleteByOrderIdAsync(int orderId);
    }
}
