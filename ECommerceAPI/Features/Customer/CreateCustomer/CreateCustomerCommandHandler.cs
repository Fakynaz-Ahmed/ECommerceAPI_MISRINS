using ECommerceAPI.Features.Customer.CreateCustomer.Dtos;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Customer.CreateCustomer
{
   
    public class CreateCustomerCommandHandler(ICustomerRepository _customerRepository, ECommerceDbContext _dbContext) : IRequestHandler<CreateCustomerCommand, ResponseResult<CreatedCustomerResponseDto>>
    {
        public async Task<ResponseResult<CreatedCustomerResponseDto>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            if (await _customerRepository.IsExist(c => c.Email == request.email))
                return ResponseResult<CreatedCustomerResponseDto>.FailResponse("Email already exist");
            if (await _customerRepository.IsExist(c => c.PhoneNumber==request.phone))
                return ResponseResult<CreatedCustomerResponseDto>.FailResponse("PhoneNumber already exist");
            var newCustomer = new Domain.Entities.Customer
            {
                FullName = request.fullName,
                Email = request.email,
                PhoneNumber = request.phone
            };

            await _customerRepository.AddAsync(newCustomer);
            await _dbContext.SaveChangesAsync();
            var response = new CreatedCustomerResponseDto
            {
                Id = newCustomer.Id,
                FullName = newCustomer.FullName,
                Email = newCustomer.Email,
            };
            return ResponseResult<CreatedCustomerResponseDto>.SuccessResponse(response, "Customer created successfully");
        }
    }
}
