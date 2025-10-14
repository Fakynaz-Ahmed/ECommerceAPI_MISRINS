using ECommerceAPI.Features.Order.GetOrderById.Dtos;
using ECommerceAPI.Shared.Interfaces.Repositories;
using ECommerceAPI.Shared.Response;
using MediatR;

namespace ECommerceAPI.Features.Order.GetOrderById
{
 
    public class GetOrderByIdQueryHandler(IOrderRepository _orderRepository) : IRequestHandler<GetOrderByIdQuery, ResponseResult<OrderByIdResponseDto>>
    {
        public async Task<ResponseResult<OrderByIdResponseDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order =await _orderRepository.GetOrderByIdAsync(request.OrderId);
            if (order == null)
                return ResponseResult<OrderByIdResponseDto>.FailResponse($"Order with Id = {request.OrderId} not found");
            var orderResponseDto = new OrderByIdResponseDto()
            {
                OrderId = order.Id,
                CustomerName = order.Customer.FullName,
                Status = order.Status.ToString(),
                numberOfProducts = order.OrderItems.Count
            };
            return ResponseResult<OrderByIdResponseDto>.SuccessResponse(orderResponseDto, "");

        }
    }
}
