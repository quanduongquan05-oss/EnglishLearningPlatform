using EnglishLearningPlatform.Data;
using EnglishLearningPlatform.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnglishLearningPlatform.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISessionService _sessionService;
        private readonly IAuthService _authService;

        public AdminController(ApplicationDbContext context, ISessionService sessionService, IAuthService authService)
        {
            _context = context;
            _sessionService = sessionService;
            _authService = authService;
        }

        // Middleware kiểm tra admin
        private async Task<bool> CheckAdminAccess()
        {
            if (!_sessionService.IsLoggedIn())
                return false;

            var currentUser = _sessionService.GetCurrentUser();
            return await _authService.IsAdminAsync(currentUser.UserId);
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            if (!await CheckAdminAccess())
                return RedirectToAction("Login", "Account");

            var stats = new
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalEnrollments = await _context.UserCourses.CountAsync(),
                TodayRegistrations = await _context.Users
                    .Where(u => u.CreatedAt.Date == DateTime.Today)
                    .CountAsync(),
                TotalRevenue = await _context.Courses
                    .Where(c => !c.IsFree)
                    .SumAsync(c => c.Price)
            };

            ViewBag.Stats = stats;
            return View();
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Users()
        {
            if (!await CheckAdminAccess())
                return RedirectToAction("Login", "Account");

            var users = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Select(u => new
                {
                    u.UserId,
                    u.Email,
                    u.FullName,
                    u.Level,
                    u.CreatedAt,
                    u.IsActive,
                    Roles = string.Join(", ", u.UserRoles.Select(ur => ur.Role.RoleName)),
                    CourseCount = u.UserCourses.Count
                })
                .ToListAsync();

            ViewBag.Users = users;
            return View();
        }

        // GET: /Admin/Courses
        public async Task<IActionResult> Courses()
        {
            if (!await CheckAdminAccess())
                return RedirectToAction("Login", "Account");

            var courses = await _context.Courses.ToListAsync();
            return View(courses);
        }

        // POST: /Admin/DeleteCourse
        [HttpPost]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (!await CheckAdminAccess())
                return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null)
                    return Json(new { success = false, message = "Khóa học không tồn tại" });

                // Soft delete - chỉ set IsActive = false
                course.IsActive = false;
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Đã xóa khóa học thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // POST: /Admin/DeleteUser
        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!await CheckAdminAccess())
                return Json(new { success = false, message = "Unauthorized" });

            try
            {
                var currentUser = _sessionService.GetCurrentUser();
                if (id == currentUser.UserId)
                    return Json(new { success = false, message = "Không thể xóa tài khoản của chính mình" });

                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return Json(new { success = false, message = "Người dùng không tồn tại" });

                // Soft delete
                user.IsActive = false;
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Đã xóa người dùng thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }
    }
}