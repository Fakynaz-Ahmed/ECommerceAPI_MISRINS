using MediatR;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Shared.Response;
using ECommerceAPI.Features.Customer.GetAllCustomers.Dtos;

namespace ECommerceAPI.Features.Customer.GetAllCustomers
{
    public record GetAllCustomersQuery() : IRequest<ResponseResult<List<CustomerResponseDto>>>;
  
}
