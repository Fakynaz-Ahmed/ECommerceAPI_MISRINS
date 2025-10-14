using MediatR;

namespace ECommerceAPI.Features.Product.GetProductById
{
    public record GetProductByIdQuery(int productId) : IRequest<Domain.Entities.Product>;

}
