using bienbadong.Models;
using Microsoft.AspNetCore.Mvc;

namespace bienbadong.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Index(ContactForm form)
        {
            if (!ModelState.IsValid) return View(form);

            // TODO: Gửi email hoặc lưu DB
            TempData["Success"] = "Cảm ơn bạn! Chúng tôi sẽ liên hệ sớm.";
            return RedirectToAction("Index");
        }
    }
}
