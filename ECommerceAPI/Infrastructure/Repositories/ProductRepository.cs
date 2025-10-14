using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;

namespace ECommerceAPI.Infrastructure.Repositories
{
    public class ProductRepository(ECommerceDbContext _dbContext) : GenericRepository<Domain.Entities.Product>(_dbContext), IProductRepository
    {
    }
}
