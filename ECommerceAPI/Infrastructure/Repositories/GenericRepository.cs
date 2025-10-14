using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerceAPI.Infrastructure.Repositories
{
    public class GenericRepository<T>(ECommerceDbContext _dbContext) : IGenericRepository<T> where T : class
    {
        public async Task<T> AddAsync(T entity)
        {
            await _dbContext.AddAsync(entity);
            return entity;
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var items = await _dbContext.Set<T>().ToListAsync();
            return items;
        }
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id).AsTask();
        }
        public Task<T> UpdateAsync(T entity)
        {
            _dbContext.Update(entity);
            return Task.FromResult(entity);
        }
        public async Task<bool> IsExist(Expression<Func<T , bool>> predicate)
        {
            return await _dbContext.Set<T>().AnyAsync(predicate);
        }
    }
}
