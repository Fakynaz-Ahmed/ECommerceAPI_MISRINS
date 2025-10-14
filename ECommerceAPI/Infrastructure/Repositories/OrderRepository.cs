using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infrastructure.Repositories
{
    public class OrderRepository(ECommerceDbContext _dbContext) : GenericRepository<Order>(_dbContext) , IOrderRepository
    {
        public async Task<Order> GetOrderByIdAsync(int id)
        {
            var customer = await _dbContext.Orders.Where(o => o.Id == id)
                                             .Include(o => o.OrderItems)
                                             .Include(o=>o.Customer)
                                             .FirstOrDefaultAsync();
            return customer;
        }
    }
}
