using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnglishLearningPlatform.Data;
using EnglishLearningPlatform.Models;

namespace EnglishLearningPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgressController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProgressController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/progress
        [HttpPost]
        public async Task<ActionResult> UpdateProgress([FromBody] ProgressUpdate request)
        {
            var progress = await _context.UserProgress // SỬA: UserProgresses -> UserProgress
                .FirstOrDefaultAsync(p => p.UserId == request.UserId && p.LessonId == request.LessonId);

            if (progress == null)
            {
                progress = new UserProgress
                {
                    UserId = request.UserId,
                    CourseId = request.CourseId,
                    LessonId = request.LessonId,
                    Completed = request.Completed,
                    Score = request.Score,
                    TimeSpent = request.TimeSpent,
                    LastAccessed = DateTime.UtcNow
                };
                _context.UserProgress.Add(progress); // SỬA: UserProgresses -> UserProgress
            }
            else
            {
                progress.Completed = request.Completed;
                progress.Score = request.Score;
                progress.TimeSpent = request.TimeSpent;
                progress.LastAccessed = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Progress updated successfully" });
        }

        // GET: api/progress/user/1
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<object>> GetUserProgress(int userId)
        {
            var progress = await _context.UserProgress // SỬA: UserProgresses -> UserProgress
                .Where(p => p.UserId == userId)
                .Include(p => p.Course)
                .Include(p => p.Lesson)
                .Select(p => new
                {
                    p.ProgressId,
                    p.CourseId,
                    p.LessonId,
                    CourseTitle = p.Course.Title,
                    LessonTitle = p.Lesson.Title,
                    p.Completed,
                    p.Score,
                    p.TimeSpent,
                    p.LastAccessed
                })
                .OrderByDescending(p => p.LastAccessed)
                .ToListAsync();

            var stats = new
            {
                TotalLessonsStarted = progress.Count,
                CompletedLessons = progress.Count(p => p.Completed),
                TotalStudyTime = progress.Sum(p => p.TimeSpent ?? 0),
                AverageScore = progress.Where(p => p.Score.HasValue).Average(p => p.Score.Value)
            };

            return Ok(new { Progress = progress, Statistics = stats });
        }
    }

    public class ProgressUpdate
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int LessonId { get; set; }
        public bool Completed { get; set; }
        public int? Score { get; set; }
        public int TimeSpent { get; set; }
    }
}