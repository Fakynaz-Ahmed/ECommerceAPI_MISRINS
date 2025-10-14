using ECommerceAPI.Domain.Enums;
using ECommerceAPI.Features.Product.GetProductById;
using ECommerceAPI.Features.Product.UpdateProductStock;
using ECommerceAPI.Infrastructure.Persistence.Data;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Order.UpdateOrderStatus
{
    
    public class UpdateOrderStatusCommandHandler(ECommerceDbContext _dbContext,IOrderRepository _orderRepository , IMediator _mediator) : IRequestHandler<UpdateOrderStatusCommand, ResponseResult<string>>
    {
        public async Task<ResponseResult<string>> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetOrderByIdAsync(request.orderId);
            if (order == null)
                return ResponseResult<string>.FailResponse("Order not found");

            if(order.Status == OrderStatus.Delivered)
                return ResponseResult<string>.FailResponse("Order status already Delivered");

            if (!Enum.TryParse<OrderStatus>(request.status, true, out var newStatus))
                return ResponseResult<string>.FailResponse("Status not valid");

            order.Status = newStatus;
            await _orderRepository.UpdateAsync(order);

            foreach (var item in order.OrderItems)
            {
                var product = await _mediator.Send(new GetProductByIdQuery(item.Id));
                if (product != null)
                {
                    var isUpdateStock = await _mediator.Send(new UpdateProductStockCommand(product));
                    if (!isUpdateStock)
                        return ResponseResult<string>.FailResponse($"Product with Id = {item.Id} is out of stock");
                }
            }

            await _dbContext.SaveChangesAsync();
            return ResponseResult<string>.SuccessResponse(string.Empty, "Order status and product stock updated successfully");
        }
    }
}
