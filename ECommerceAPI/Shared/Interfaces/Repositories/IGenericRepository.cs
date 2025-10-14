using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerceAPI.Shared.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        public Task<T> AddAsync(T entity);
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<T?> GetByIdAsync(int id);
        public Task<T> UpdateAsync(T entity);
        Task<bool> IsExist(Expression<Func<T, bool>> predicate);

    }
}
