using Order.ApplicationCore.Contracts.Repositories;
using Order.ApplicationCore.Contracts.Services;
using OrderDetailEntity = Order.ApplicationCore.Entities.OrderDetail;

namespace Order.Infrastructure.Services
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailRepository _detailRepo;

        public OrderDetailService(IOrderDetailRepository detailRepo)
        {
            _detailRepo = detailRepo;
        }

        public Task<IEnumerable<OrderDetailEntity>> GetOrderDetailsByOrderIdAsync(int orderId)
            => _detailRepo.GetByOrderIdAsync(orderId);
    }
}
