using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test_01K.Data;
using test_01K.Models;
using test_01K.Dtos.Tickets;

namespace test_01K.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Administrador,Admin")]
    [Route("api/[controller]")]

    [ApiController]
    public class TicketsApiController : ControllerBase
    {
        private readonly AppDBContext _context;

        public TicketsApiController(AppDBContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request)
        {
            if (request.StatusId.HasValue && !await _context.StatusTicket.AnyAsync(s => s.Id == request.StatusId.Value))
            {
                ModelState.AddModelError(nameof(request.StatusId), "El estado indicado no existe.");
                return ValidationProblem(ModelState);
            }

            if (request.PriorityId.HasValue && !await _context.PriorityTicket.AnyAsync(p => p.Id == request.PriorityId.Value))
            {
                ModelState.AddModelError(nameof(request.PriorityId), "La prioridad indicada no existe.");
                return ValidationProblem(ModelState);
            }

            var ticket = new Ticket
            {
                Title = request.Title,
                Description = request.Description,
                StatusId = request.StatusId,
                PriorityId = request.PriorityId,
                CreatedById = User.FindFirstValue(ClaimTypes.NameIdentifier),
                CreatedAt = DateTime.UtcNow,
                TicketNumber = $"TK-{Guid.NewGuid():N}"[..15].ToUpperInvariant()
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
            return StatusCode(201, ticket);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}