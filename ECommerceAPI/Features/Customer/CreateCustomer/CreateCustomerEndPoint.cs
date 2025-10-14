using ECommerceAPI.Features.Customer.CreateCustomer.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Features.Customer.CreateCustomer
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController(IMediator _mediator) : ControllerBase
    {
        
        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerRequestDto request)
        {
            var result = await _mediator.Send(new CreateCustomerCommand(request.FullName, request.Email, request.Phone));

            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
