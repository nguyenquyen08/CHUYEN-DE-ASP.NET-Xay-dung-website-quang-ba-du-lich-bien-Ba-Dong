using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bienbadong.Data;

namespace bienbadong.Controllers
{
    public class TourController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TourController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? category)
        {
            var tours = _context.Tours.AsQueryable();
            if (!string.IsNullOrEmpty(category))
                tours = tours.Where(t => t.Category == category);

            ViewBag.Category = category;
            return View(await tours.ToListAsync());
        }

        public async Task<IActionResult> Detail(int id)
        {
            var tour = await _context.Tours.FindAsync(id);
            if (tour == null) return NotFound();
            return View(tour);
        }
    }
}