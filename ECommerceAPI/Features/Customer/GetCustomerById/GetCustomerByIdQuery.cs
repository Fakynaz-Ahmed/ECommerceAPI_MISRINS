using ECommerceAPI.Features.Customer.GetAllCustomers.Dtos;
using ECommerceAPI.Features.Customer.GetCustomerById.Dtos;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Customer.GetCustomerById
{
    public record GetCustomerByIdQuery(int customerId) : IRequest<ResponseResult<CutomerByIdResponseDto>>;

}
