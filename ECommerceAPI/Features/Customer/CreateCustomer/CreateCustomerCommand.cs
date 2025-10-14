using ECommerceAPI.Features.Customer.CreateCustomer.Dtos;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Customer.CreateCustomer
{
    public record CreateCustomerCommand(string fullName, string email, string phone) : IRequest<ResponseResult<CreatedCustomerResponseDto>>;
 
}
