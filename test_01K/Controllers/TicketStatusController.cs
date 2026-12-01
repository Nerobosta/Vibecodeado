using test_01K.Data;
using test_01K.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskWeb.Controllers
{
    [Authorize(Roles = "Administrador,Admin")]
    public class TicketStatusController : Controller
    {
        private AppDBContext AppDBContext;

        public TicketStatusController(AppDBContext DbContext)
        {
            AppDBContext = DbContext;
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var ticketStatus = AppDBContext.StatusTicket// (o el nombre de tu DbSet para los estados)
                .FirstOrDefault(s => s.Id == id);

            if (ticketStatus == null)
            {
                return NotFound();
            }

            return View(ticketStatus);
        }
        public IActionResult Index()
        {
            List<StatusTicket> ticketStatus = AppDBContext.StatusTicket.ToList();
            return View(ticketStatus);
        }
        [HttpGet]
        public
            IActionResult Create()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ticketstatus = AppDBContext.StatusTicket.Find(id);
            if (ticketstatus == null)
            {
                return NotFound();
            }
            return View(ticketstatus);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StatusTicket ticketStatus)
        {
            if (ModelState.IsValid)
            {
                AppDBContext.StatusTicket.Add(ticketStatus);
                await AppDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(ticketStatus);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StatusTicket ticketStatus)
        {
            if (ModelState.IsValid)
            {
                AppDBContext.StatusTicket.Update(ticketStatus);
                await AppDBContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(ticketStatus);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ticketStatus = AppDBContext.StatusTicket.Find(id);
            if (ticketStatus == null)
            {
                return NotFound();
            }
            AppDBContext.StatusTicket.Remove(ticketStatus);
            await AppDBContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}