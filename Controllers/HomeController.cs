using bienbadong.Data;
using bienbadong.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bienbadong.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featuredTours = await _context.Tours
                                              .OrderByDescending(t => t.Id)
                                              .Take(6)
                                              .ToListAsync();

            ViewBag.FeaturedTours = featuredTours;

            return View();
        }
    }
}
