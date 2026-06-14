using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bienbadong.Data;
using bienbadong.Models;

namespace bienbadong.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Booking
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Tours = await _context.Tours.ToListAsync();
            return View(new Booking());
        }

        // POST: /Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Tours = await _context.Tours.ToListAsync();
                return View(booking);
            }

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đặt tour thành công! Chúng tôi sẽ liên hệ bạn sớm.";
            return RedirectToAction(nameof(Success));
        }

        public IActionResult Success() => View();
    }
}