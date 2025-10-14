using ECommerceAPI.Features.Order.UpdateOrderStatus.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Features.Order.UpdateOrderStatus
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IMediator _mediator) : ControllerBase
    {
      
        [HttpPost("UpdateOrderStatus/{orderId}")]
        public async Task<ActionResult> UpdateOrderStatus(int orderId,UpdateOrderStatusRequestDto requestDto)
        {
            var result = await _mediator.Send(new UpdateOrderStatusCommand(orderId , requestDto.OrderStatus));
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
