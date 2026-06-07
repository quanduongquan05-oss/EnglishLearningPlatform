using EnglishLearningPlatform.Services;
using Microsoft.AspNetCore.Mvc;

namespace EnglishLearningPlatform.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ISessionService _sessionService;

        public AccountController(IAuthService authService, ISessionService sessionService)
        {
            _authService = authService;
            _sessionService = sessionService;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            if (_sessionService.IsLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var user = await _authService.LoginAsync(email, password);
                if (user == null)
                {
                    ViewBag.Error = "Email hoặc mật khẩu không đúng";
                    return View();
                }

                _sessionService.SetUserSession(user);

                // Kiểm tra nếu là admin
                var isAdmin = await _authService.IsAdminAsync(user.UserId);
                if (isAdmin)
                {
                    HttpContext.Session.SetString("IsAdmin", "true");
                    return RedirectToAction("Dashboard", "Admin");
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            if (_sessionService.IsLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword, string fullName, string phoneNumber)
        {
            try
            {
                if (password != confirmPassword)
                {
                    ViewBag.Error = "Mật khẩu xác nhận không khớp";
                    return View();
                }

                var user = await _authService.RegisterAsync(email, password, fullName, phoneNumber);
                _sessionService.SetUserSession(user);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            _sessionService.ClearSession();
            return RedirectToAction("Index", "Home");
        }
    }
}