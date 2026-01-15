using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_BallotBins.Data;
using MVC_BallotBins.Models;

namespace MVC_BallotBins.Controllers
{
    public class PostsController : Controller
    {
        private readonly BallotBinContext _context;

        public PostsController(BallotBinContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";
        private IActionResult NotAdminRedirect() => RedirectToAction("Login", "Account");

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return NotAdminRedirect();

            var items = await _context.Afvaldetecties
                .OrderByDescending(x => x.Tijd)
                .ToListAsync();

            return View(items);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (!IsAdmin()) return NotAdminRedirect();
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var item = await _context.Afvaldetecties.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return NotAdminRedirect();

            return View(new TableAfvaldetectie { Tijd = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TableAfvaldetectie item)
        {
            if (!IsAdmin()) return NotAdminRedirect();

            if (string.IsNullOrWhiteSpace(item.Id))
                ModelState.AddModelError(nameof(TableAfvaldetectie.Id), "Id is verplicht (max 10 tekens).");

            if (!ModelState.IsValid) return View(item);

            if (item.Tijd == default) item.Tijd = DateTime.Now;

            _context.Afvaldetecties.Add(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (!IsAdmin()) return NotAdminRedirect();
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var item = await _context.Afvaldetecties.FindAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, TableAfvaldetectie item)
        {
            if (!IsAdmin()) return NotAdminRedirect();
            if (id != item.Id) return NotFound();

            if (!ModelState.IsValid) return View(item);

            _context.Update(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (!IsAdmin()) return NotAdminRedirect();
            if (string.IsNullOrWhiteSpace(id)) return NotFound();

            var item = await _context.Afvaldetecties.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (!IsAdmin()) return NotAdminRedirect();

            var item = await _context.Afvaldetecties.FindAsync(id);
            if (item != null)
            {
                _context.Afvaldetecties.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
