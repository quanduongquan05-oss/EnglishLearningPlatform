using Microsoft.AspNetCore.Mvc;
using EnglishLearningPlatform.Data;

namespace EnglishLearningPlatform.Controllers
{
    public class StatusController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatusController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var status = new
            {
                Application = "✅ Đang chạy",
                Database = _context.Database.CanConnect() ? "✅ Kết nối thành công" : "❌ Lỗi kết nối",
                CoursesCount = _context.Courses.Count(),
                Timestamp = DateTime.Now
            };

            return Json(status);
        }
    }
}