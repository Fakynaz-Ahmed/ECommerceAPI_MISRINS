using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Product.UpdateProductStock
{
    
    public class UpdateProductStockCommandHandler(ECommerceDbContext _dbContext , IProductRepository _productRepository) : IRequestHandler<UpdateProductStockCommand, bool>
    {
        
        public async Task<bool> Handle(UpdateProductStockCommand request, CancellationToken cancellationToken)
        {
            request.Product.Stock -= 1;
            await _productRepository.UpdateAsync(request.Product);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
