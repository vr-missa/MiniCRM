using Core.Application.DTOs;
using Core.Application.Features.Customers.Commands;
using Core.Application.Features.Customers.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomersController(IMediator mediator) => _mediator = mediator;

        [HttpGet("GetAllCustomers")]
        public async Task<ActionResult<List<CustomerDto>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllCustomersQuery());
            return Ok(result);
        }

        [HttpGet("GetCustomerDetailsById/{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            var dto = await _mediator.Send(new GetCustomerByIdQuery(id));
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpPost("AddNewCustomer")]
        public async Task<ActionResult<int>> Create([FromBody] CreateCustomerCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpDelete("DeleteCustomer/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _mediator.Send(new DeleteCustomerCommand(id));
            return NoContent();
        }
    }
}
