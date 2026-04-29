using Microsoft.EntityFrameworkCore;
using Order.ApplicationCore.Contracts.Repositories;
using OrderEntity = Order.ApplicationCore.Entities.Order;
using Order.Infrastructure.Data;

namespace Order.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrderDbContext _db;

        public OrderRepository(OrderDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<OrderEntity>> GetAllAsync()
        {
            return await _db.Orders.Include(o => o.OrderDetails).ToListAsync();
        }

        public async Task<OrderEntity> GetByIdAsync(int id)
        {
            return await _db.Orders.Include(o => o.OrderDetails)
                                   .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<OrderEntity>> GetByCustomerIdAsync(int customerId)
        {
            return await _db.Orders.Include(o => o.OrderDetails)
                                   .Where(o => o.CustomerId == customerId)
                                   .ToListAsync();
        }

        public async Task<OrderEntity> AddAsync(OrderEntity order)
        {
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public async Task<OrderEntity> UpdateAsync(OrderEntity order)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Orders.FindAsync(id);
            if (entity == null) return false;

            _db.Orders.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
