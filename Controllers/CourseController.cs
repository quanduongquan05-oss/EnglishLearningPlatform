using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnglishLearningPlatform.Data;
using EnglishLearningPlatform.Models;

namespace EnglishLearningPlatform.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CourseController> _logger;

        public CourseController(ApplicationDbContext context, ILogger<CourseController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Course
        public async Task<IActionResult> Index()
        {
            try
            {
                var courses = await _context.Courses
                    .Where(c => c.IsActive)
                    .OrderByDescending(c => c.IsFree)
                    .ThenByDescending(c => c.CreatedAt)
                    .ToListAsync();

                return View(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading courses for Index page");
                return View(new List<Course>());
            }
        }

        // GET: /Course/Learn/1
        public async Task<IActionResult> Learn(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Lessons.OrderBy(l => l.OrderIndex))
                    .FirstOrDefaultAsync(c => c.CourseId == id);

                if (course == null)
                {
                    return NotFound();
                }

                return View(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading course for learning ID: {id}");
                return NotFound();
            }
        }

        // GET: /Course/LessonContent/5
        public async Task<IActionResult> LessonContent(int id)
        {
            try
            {
                var lesson = await _context.Lessons
                    .Include(l => l.Course)
                    .Include(l => l.Exercises.OrderBy(e => e.OrderIndex))
                    .FirstOrDefaultAsync(l => l.LessonId == id);

                if (lesson == null)
                {
                    return NotFound();
                }

                return View(lesson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error loading lesson content ID: {id}");
                return NotFound();
            }
        }

        // API: GET /Course/GetCourses
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            try
            {
                var courses = await _context.Courses
                    .Where(c => c.IsActive)
                    .OrderByDescending(c => c.IsFree)
                    .ThenByDescending(c => c.CreatedAt)
                    .Select(c => new
                    {
                        id = c.CourseId,
                        title = c.Title,
                        description = c.Description,
                        category = c.Level ?? "beginner",
                        isFree = c.IsFree,
                        price = c.Price > 0 ? $"{c.Price:N0} VNĐ" : "MIỄN PHÍ",
                        image = c.Thumbnail,
                        duration = $"{c.Duration / 60} giờ",
                        students = 1250,
                        totalLessons = c.Lessons.Count,
                        freeLessons = c.Lessons.Count(l => l.IsFree),
                        difficultyLevel = 2
                    })
                    .ToListAsync();

                return Json(courses);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Lỗi tải dữ liệu khóa học" });
            }
        }

        // API: POST /Course/Enroll/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int id)
        {
            try
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null)
                {
                    return Json(new { success = false, message = "Khóa học không tồn tại" });
                }

                return Json(new
                {
                    success = true,
                    message = $"Đăng ký khóa học '{course.Title}' thành công!",
                    isFree = course.IsFree,
                    courseId = course.CourseId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error enrolling in course ID: {id}");
                return Json(new { success = false, message = "Lỗi hệ thống khi đăng ký" });
            }
        }
    }
}