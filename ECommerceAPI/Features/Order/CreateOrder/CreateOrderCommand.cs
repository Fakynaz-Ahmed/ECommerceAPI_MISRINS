using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Features.Order.CreateOrder.Dtos;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Order.CreateOrder
{
    public record CreateOrderCommand(int customerId , List<int> ProductIds) : IRequest<ResponseResult<CreatedOrderResponseDto>>;

}
