using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnglishLearningPlatform.Data;
using EnglishLearningPlatform.Models;

namespace EnglishLearningPlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var featuredCourses = await _context.Courses
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .Take(6)
                .ToListAsync();

            ViewData["Title"] = "Học Tiếng Anh Online - EnglishMaster";
            return View(featuredCourses);
        }

        public IActionResult About()
        {
            ViewData["Title"] = "Về Chúng Tôi";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Title"] = "Liên Hệ";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AICoaching()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}