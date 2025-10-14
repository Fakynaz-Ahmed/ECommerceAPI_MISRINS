using ECommerceAPI.Features.Order.GetOrderById.Dtos;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Order.GetOrderById
{
    public record GetOrderByIdQuery(int OrderId) : IRequest<ResponseResult<OrderByIdResponseDto>>
    {
    }

}
