using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using test_01K.Data;
using test_01K.Models;

namespace test_01K.Controllers
{
    [Authorize(Roles = "Administrador,Admin")]
    public class PriorityTicketController : Controller
    {
        private readonly AppDBContext _context;

        public PriorityTicketController(AppDBContext context)
        {
            _context = context;
        }

        // GET: PriorityTicket
        public async Task<IActionResult> Index()
        {
            var priorities = await _context.PriorityTicket.ToListAsync();
            return View(priorities);
        }

        // GET: PriorityTicket/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PriorityTicket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PriorityTicket priorityTicket)
        {
            if (ModelState.IsValid)
            {
                // Asignamos las fechas automáticamente al crear un nuevo registro
                priorityTicket.CreatedAt = DateTime.Now;
                priorityTicket.UpdatedAt = DateTime.Now;

                _context.Add(priorityTicket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(priorityTicket);
        }

        // GET: PriorityTicket/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var priorityTicket = await _context.PriorityTicket.FindAsync(id);
            if (priorityTicket == null)
            {
                return NotFound();
            }
            return View(priorityTicket);
        }

        // POST: PriorityTicket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PriorityTicket priorityTicket)
        {
            if (id != priorityTicket.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Buscamos el registro original en la base de datos
                    var existingTicket = await _context.PriorityTicket.FindAsync(id);
                    if (existingTicket == null)
                    {
                        return NotFound();
                    }

                    // 2. Modificamos únicamente los campos editables
                    existingTicket.Name = priorityTicket.Name;
                    existingTicket.Priority = priorityTicket.Priority;

                    // 3. Actualizamos la fecha de modificación y dejamos intacto el CreatedAt original
                    existingTicket.UpdatedAt = DateTime.Now;

                    // 4. Guardamos los cambios
                    _context.Update(existingTicket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.PriorityTicket.Any(e => e.Id == priorityTicket.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(priorityTicket);
        }

        // POST: PriorityTicket/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var priorityTicket = await _context.PriorityTicket.FindAsync(id);
            if (priorityTicket != null)
            {
                _context.PriorityTicket.Remove(priorityTicket);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}