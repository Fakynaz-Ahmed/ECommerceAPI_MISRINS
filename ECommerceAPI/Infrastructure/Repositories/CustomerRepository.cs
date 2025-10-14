using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infrastructure.Repositories
{
    public class CustomerRepository(ECommerceDbContext _dbContext) : GenericRepository<Customer>(_dbContext), ICustomerRepository
    {
        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            var customer = await _dbContext.Customers.Include(c => c.Orders).ToListAsync();                                                                                     
            return customer;
        }
        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            var customer = await _dbContext.Customers.Where(c => c.Id == id)
                                             .Include(c => c.Orders)
                                             .ThenInclude(o => o.OrderItems)
                                             .FirstOrDefaultAsync();
            return customer;
        }
    }
}
