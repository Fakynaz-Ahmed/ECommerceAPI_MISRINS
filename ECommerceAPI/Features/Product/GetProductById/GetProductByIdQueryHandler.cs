using ECommerceAPI.Shared.Interfaces.Repositories;
using MediatR;

namespace ECommerceAPI.Features.Product.GetProductById
{
   
    public class GetProductByIdQueryHandler(IProductRepository _productRepository) : IRequestHandler<GetProductByIdQuery, Domain.Entities.Product>
    {
       
        public async Task<Domain.Entities.Product> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var Product =await _productRepository.GetByIdAsync(request.productId);
            return Product;
        }
    }
}
