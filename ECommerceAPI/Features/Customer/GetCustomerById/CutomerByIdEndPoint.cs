using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.Features.Customer.GetCustomerById
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController(IMediator _mediator) : ControllerBase
    {
       
        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            var result = await _mediator.Send(new GetCustomerByIdQuery(customerId));
            if (result.Success)
            {
                return Ok(result);
            }
            return NotFound(result);
        }

    }
}
