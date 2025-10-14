using ECommerceAPI.Features.Customer.GetAllCustomers.Dtos;
using ECommerceAPI.Features.Customer.GetCustomerById.Dtos;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Customer.GetCustomerById
{
   
    public class GetCustomerByIdQueryHandler(ICustomerRepository _customerRepository) : IRequestHandler<GetCustomerByIdQuery, ResponseResult<CutomerByIdResponseDto>>
    {
        public async Task<ResponseResult<CutomerByIdResponseDto>> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            var customer =await _customerRepository.GetCustomerByIdAsync(request.customerId);
            if (customer == null)
            {
                return ResponseResult<CutomerByIdResponseDto>.FailResponse("Customer not found.");
            }
            var customerDto = new CutomerByIdResponseDto
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Orders = customer.Orders.Select(o => new OrderRelatedToCustomerByIdResponseDto
                {
                    Id = o.Id,
                    Status = o.Status.ToString(),
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice,
                    OrderItems = o.OrderItems.Select(oi => new ProductToOrderToCustomerByIdResponseDto
                    {
                        
                        Name = oi.Name,
                        Price = oi.Price,

                    }).ToList()

                }).ToList()
            };
            return ResponseResult<CutomerByIdResponseDto>.SuccessResponse(customerDto, "Customer retrieved successfully.");
        }
    }
}
