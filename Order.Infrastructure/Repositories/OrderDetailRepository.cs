using Microsoft.EntityFrameworkCore;
using Order.ApplicationCore.Contracts.Repositories;
using OrderDetailEntity = Order.ApplicationCore.Entities.OrderDetail;
using Order.Infrastructure.Data;

namespace Order.Infrastructure.Repositories
{
    public class OrderDetailRepository : IOrderDetailRepository
    {
        private readonly OrderDbContext _db;

        public OrderDetailRepository(OrderDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<OrderDetailEntity>> GetByOrderIdAsync(int orderId)
        {
            return await _db.OrderDetails
                .Where(d => d.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderDetailEntity>> AddRangeAsync(IEnumerable<OrderDetailEntity> details)
        {
            _db.OrderDetails.AddRange(details);
            await _db.SaveChangesAsync();
            return details;
        }

        public async Task<bool> DeleteByOrderIdAsync(int orderId)
        {
            var details = await _db.OrderDetails
                .Where(d => d.OrderId == orderId)
                .ToListAsync();

            if (!details.Any())
                return false;

            _db.OrderDetails.RemoveRange(details);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
