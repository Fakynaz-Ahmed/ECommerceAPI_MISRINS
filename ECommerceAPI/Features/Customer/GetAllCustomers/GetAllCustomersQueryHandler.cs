using ECommerceAPI.Features.Customer.GetAllCustomers.Dtos;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Customer.GetAllCustomers
{
   
    public class GetAllCustomersQueryHandler(ICustomerRepository _customerRepository) : IRequestHandler<GetAllCustomersQuery, ResponseResult<List<CustomerResponseDto>>>
    {
        public async Task<ResponseResult<List<CustomerResponseDto>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            var Customers =await _customerRepository.GetAllCustomersAsync();
            if (Customers == null || !Customers.Any())
            {
                return ResponseResult<List<CustomerResponseDto>>.FailResponse("No customers found.");
            }
            var customerDtos = Customers.Select(c => new CustomerResponseDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                Orders = c.Orders.Select(o => new OrderRelatedToCustomerResponseDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice
                }).ToList()
            }).ToList();
            return ResponseResult<List<CustomerResponseDto>>.SuccessResponse(customerDtos , "Customers retrieved successfully.");
        }
    }
}
