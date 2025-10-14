using ECommerceAPI.Domain.Entities;

namespace ECommerceAPI.Shared.Interfaces.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order> GetOrderByIdAsync(int id);
    }
}
