using System.Collections.Generic;
using System.Threading.Tasks;
using OrderDetailEntity = Order.ApplicationCore.Entities.OrderDetail;

namespace Order.ApplicationCore.Contracts.Services
{
    public interface IOrderDetailService
    {
        Task<IEnumerable<OrderDetailEntity>> GetOrderDetailsByOrderIdAsync(int orderId);
    }
}
