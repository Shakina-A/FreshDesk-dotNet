using FreshDeskApi.Models;
using FreshDeskApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FreshDeskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly TicketService _service;

        public TicketController(TicketService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.GetTickets());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ticket ticket)
            => Ok(await _service.CreateTicket(ticket));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Ticket ticket)
            => Ok(await _service.UpdateTicket(id, ticket));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteTicket(id);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _service.GetTicketById(id));
    }
}