using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Order.UpdateOrderStatus
{
    public record UpdateOrderStatusCommand(int orderId , string status) : IRequest<ResponseResult<string>>
    {
    }
}
