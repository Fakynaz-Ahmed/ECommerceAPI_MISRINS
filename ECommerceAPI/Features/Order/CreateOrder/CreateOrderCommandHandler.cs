using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Features.Customer.GetCustomerById;
using ECommerceAPI.Features.Order.CreateOrder.Dtos;
using ECommerceAPI.Features.Product.GetProductById;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Order.CreateOrder
{
   
    public class CreateOrderCommandHandler(ECommerceDbContext _dbContext , IOrderRepository _orderRepository ,IMediator _mediator) : IRequestHandler<CreateOrderCommand, ResponseResult<CreatedOrderResponseDto>>
    {
        public async Task<ResponseResult<CreatedOrderResponseDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var customer = await _mediator.Send(new GetCustomerByIdQuery(request.customerId));
            if (!customer.Success)
                return ResponseResult<CreatedOrderResponseDto>.FailResponse($"Exam with Id = {request.customerId} Not Found");
            List<Domain.Entities.Product> products = new List<Domain.Entities.Product>();
            foreach (var productId in request.ProductIds)
            {
                var product = await _mediator.Send(new Features.Product.GetProductById.GetProductByIdQuery(productId));
                if (product == null)
                    return ResponseResult<CreatedOrderResponseDto>.FailResponse($"Product with Id = {productId} Not Found");
                products.Add(product);
            }
           
            var order = new Domain.Entities.Order
            {
                CustomerId = request.customerId,
                OrderItems = products
            };
            order.CalculateTotalPrice();
            await _orderRepository.AddAsync(order);
            int IsSaved =await _dbContext.SaveChangesAsync();
            if(IsSaved == 0 )
                return ResponseResult<CreatedOrderResponseDto>.FailResponse("Order Not Saved");
            var createdOrderDto = new CreatedOrderResponseDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalPrice = order.TotalPrice,
                Status = order.Status.ToString()
            };
            return ResponseResult<CreatedOrderResponseDto>.SuccessResponse(createdOrderDto, "Order Created Successfully");
        }
    }
}
