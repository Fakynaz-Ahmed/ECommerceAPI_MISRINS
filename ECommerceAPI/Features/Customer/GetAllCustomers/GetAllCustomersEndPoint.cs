using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Features.Customer.GetAllCustomers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController(IMediator _mediator) : ControllerBase
    {  
        [HttpGet("GetAllCustomers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var result = await _mediator.Send(new GetAllCustomersQuery());
            if (result.Success)
            {
                return Ok(result);
            }
            return NotFound(result);
        }
    }
}
