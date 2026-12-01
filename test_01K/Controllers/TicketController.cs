using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test_01K.Data;
using test_01K.Models;
using test_01K.viewModels;

namespace test_01K.Controllers
{
    [Authorize] // 🔒 Protege todo el controlador para que requiera inicio de sesión
    public class TicketController : Controller
    {
        private readonly AppDBContext _db;

        public TicketController(AppDBContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult MyTickets()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var tickets = _db.Tickets
                .Include(t => t.Status)
                .Include(t => t.Priority)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Where(t => t.CreatedById == userId || t.AssignedToId == userId)
                .ToList();

            return View(tickets);
        }

        [HttpGet]
        public IActionResult CreateUserTicket()
        {
            return View();
        }

        // POST: Ticket/CreateUserTicket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUserTicket(CreateUserTicketViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                CreatedById = userId,
                CreatedAt = DateTime.UtcNow,
                TicketNumber = "TK-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                // Las relaciones son opcionales; evitar IDs de catálogo supuestos.
            };

            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(MyTickets));
        }

        // Vista de gestión global, solo para administradores.
        [Authorize(Roles = "Administrador,Admin")]
        [HttpGet]
        public IActionResult Index()
        {
            var tickets = _db.Tickets
                .Include(t => t.Status)
                .Include(t => t.Priority)
                .Include(t => t.CreatedBy)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
            return View(tickets);
        }

        // GET: Ticket/Details/5
        [Authorize(Roles = "Administrador,Admin,Usuario,User")]
        [HttpGet]
        public IActionResult Details(int id)
        {
            var ticket = _db.Tickets
                .Include(t => t.Status)
                .Include(t => t.Priority)
                .Include(t => t.CreatedBy)
                .Include(t => t.AssignedTo)
                .Include(t => t.ResolvedBy)
                .Include(t => t.ClosedBy)
                .FirstOrDefault(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Administrador") || User.IsInRole("Admin");
            if (!isAdmin && ticket.CreatedById != userId && ticket.AssignedToId != userId)
            {
                return Forbid();
            }

            return View(ticket);
        }

        // GET: Ticket/Create
        [Authorize(Roles = "Administrador,Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateUserTicketViewModel());
        }

        // POST: Ticket/Create
        [Authorize(Roles = "Administrador,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserTicketViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var ticket = new Ticket
            {
                Title = model.Title,
                Description = model.Description,
                CreatedById = User.FindFirstValue(ClaimTypes.NameIdentifier),
                CreatedAt = DateTime.UtcNow,
                TicketNumber = CreateTicketNumber()
            };

            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Ticket/Delete/5
        [Authorize(Roles = "Administrador,Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _db.Tickets
                .Include(t => t.Status)
                .Include(t => t.Priority)
                .FirstOrDefaultAsync(t => t.Id == id);
            return ticket == null ? NotFound() : View(ticket);
        }

        // POST: Ticket/Delete/5
        [Authorize(Roles = "Administrador,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _db.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            _db.Tickets.Remove(ticket);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private static string CreateTicketNumber() => $"TK-{Guid.NewGuid():N}"[..15].ToUpperInvariant();
    }
}