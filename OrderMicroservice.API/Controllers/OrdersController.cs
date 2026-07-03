using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderMicroservice.Application.Commands;
using OrderMicroservice.Application.DTOs;
using OrderMicroservice.Application.Queries;

namespace OrderMicroservice.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    //[Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(Guid id)
        {
            var query = new GetOrderByIdQuery(id);
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound($"Order {id} not found");
                
            return Ok(result);
        }

        [HttpGet("user/{customerId}")]
        public async Task<ActionResult<List<OrderDto>>> GetUserOrders(Guid customerId)
        {
            var query = new GetOrdersByUserQuery(customerId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetOrder), new { id = result.Id }, result);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusCommand command)
        {
            if (id != command.OrderId)
                return BadRequest("Order ID mismatch");
                
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
