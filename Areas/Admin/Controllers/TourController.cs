using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using bienbadong.Data;
using bienbadong.Models;

namespace bienbadong.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]   // chỉ Admin mới truy cập được
    public class TourController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TourController(ApplicationDbContext context) => _context = context;

        // GET: Admin/Tour
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tours.ToListAsync());
        }

        // GET: Admin/Tour/Create
        public IActionResult Create() => View();

        // POST: Admin/Tour/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tour tour, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(tour);

            if (imageFile != null && imageFile.Length > 0)
                tour.ImageUrl = await SaveImageAsync(imageFile);

            _context.Tours.Add(tour);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã thêm tour mới!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Tour/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var tour = await _context.Tours.FindAsync(id);
            if (tour == null) return NotFound();
            return View(tour);
        }

        // POST: Admin/Tour/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tour tour, IFormFile? imageFile)
        {
            if (id != tour.Id) return NotFound();
            if (!ModelState.IsValid) return View(tour);

            if (imageFile != null && imageFile.Length > 0)
                tour.ImageUrl = await SaveImageAsync(imageFile);

            _context.Update(tour);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật tour!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Tour/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var tour = await _context.Tours.FindAsync(id);
            if (tour != null)
            {
                _context.Tours.Remove(tour);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa tour!";
            }
            return RedirectToAction(nameof(Index));
        }

        // Lưu file ảnh upload vào wwwroot/images/uploads
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine("wwwroot", "images", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/uploads/{fileName}";
        }
    }
}