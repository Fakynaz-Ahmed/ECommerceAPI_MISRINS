using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Product.UpdateProductStock
{
    public record UpdateProductStockCommand(Domain.Entities.Product Product) : IRequest<bool>;

}
