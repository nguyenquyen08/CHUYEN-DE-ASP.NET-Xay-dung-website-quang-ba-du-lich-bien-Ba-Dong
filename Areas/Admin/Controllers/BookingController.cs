using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bienbadong.Data;

namespace bienbadong.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BookingController(ApplicationDbContext context) => _context = context;

        // GET: Admin/Booking
        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.Bookings.Include(b => b.Tour).AsQueryable();
            if (!string.IsNullOrEmpty(status))
                query = query.Where(b => b.Status == status);

            ViewBag.Status = status;
            return View(await query.OrderByDescending(b => b.CreatedAt).ToListAsync());
        }

        // POST: Admin/Booking/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                booking.Status = status;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật trạng thái!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Booking/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa đơn đặt tour!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}