using Microsoft.AspNetCore.Mvc;
using CharhemWeb.Data;
using System.Linq;

namespace CharhemWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Home Page
        public IActionResult Index()
        {
            var featured = _context.Products.Take(3).ToList();
            return View(featured);
        }

        // 2. Products Catalog Page
        public IActionResult Products()
        {
            var items = _context.Products.ToList();
            return View(items);
        }

        // 3. Product Detail / Dynamic About Page
        public IActionResult Details(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        // 4. About Brand Page
        public IActionResult About()
        {
            return View();
        }

        // 5. Contact Form Page
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitContact(string name, string email, string message)
        {
            // Input capture placeholder for live database analytics saving later
            TempData["SuccessMessage"] = "Thank you! Our health team will contact you shortly.";
            return RedirectToAction("Contact");
        }
    }
}