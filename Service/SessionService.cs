using EnglishLearningPlatform.Models;

namespace EnglishLearningPlatform.Services
{
    public interface ISessionService
    {
        void SetUserSession(User user);
        User GetCurrentUser();
        bool IsLoggedIn();
        bool IsAdmin();
        void ClearSession();
    }

    public class SessionService : ISessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetUserSession(User user)
        {
            _httpContextAccessor.HttpContext.Session.SetInt32("UserId", user.UserId);
            _httpContextAccessor.HttpContext.Session.SetString("Email", user.Email);
            _httpContextAccessor.HttpContext.Session.SetString("FullName", user.FullName);
            _httpContextAccessor.HttpContext.Session.SetString("Avatar", user.Avatar);
        }

        public User GetCurrentUser()
        {
            var userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId");
            if (userId == null) return null;

            return new User
            {
                UserId = userId.Value,
                Email = _httpContextAccessor.HttpContext.Session.GetString("Email"),
                FullName = _httpContextAccessor.HttpContext.Session.GetString("FullName"),
                Avatar = _httpContextAccessor.HttpContext.Session.GetString("Avatar")
            };
        }

        public bool IsLoggedIn()
        {
            return _httpContextAccessor.HttpContext.Session.GetInt32("UserId") != null;
        }

        public bool IsAdmin()
        {
            return _httpContextAccessor.HttpContext.Session.GetString("IsAdmin") == "true";
        }

        public void ClearSession()
        {
            _httpContextAccessor.HttpContext.Session.Clear();
        }
    }
}