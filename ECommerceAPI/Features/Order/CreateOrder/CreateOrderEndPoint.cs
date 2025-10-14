using ECommerceAPI.Features.Order.CreateOrder.Dtos;
using ECommerceAPI.Infrastructure.Persistence.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Features.Order.CreateOrder
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IMediator _mediator, ECommerceDbContext _dbContext) : ControllerBase
    {
      
        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand request)
        {
            var result = await _mediator.Send(request);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
