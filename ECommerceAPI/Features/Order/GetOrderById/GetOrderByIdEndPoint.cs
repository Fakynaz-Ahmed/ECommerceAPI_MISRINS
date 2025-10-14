using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Features.Order.GetOrderById
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IMediator _mediator) : ControllerBase
    {
       
        [HttpGet("{orderId}")]
        public async Task<ActionResult> GetOrderById(int orderId)
        {
            var result =await _mediator.Send(new GetOrderByIdQuery(orderId));
            if (result.Success)
                return Ok(result);
            return NotFound(result);
        }
    }
}
