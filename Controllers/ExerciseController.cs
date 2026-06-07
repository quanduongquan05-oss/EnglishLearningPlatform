using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnglishLearningPlatform.Data;
using EnglishLearningPlatform.Models;
using System.Text.Json;

namespace EnglishLearningPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExerciseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExerciseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("submit")]
        public async Task<ActionResult<object>> SubmitExercise([FromBody] ExerciseSubmission submission)
        {
            try
            {
                var exercises = await _context.Exercises
                    .Where(e => e.LessonId == submission.LessonId)
                    .OrderBy(e => e.OrderIndex)
                    .ToListAsync();

                if (!exercises.Any())
                    return BadRequest(new { success = false, error = "Không tìm thấy bài tập" });

                int correctCount = 0;
                var wrongAnswers = new List<string>();

                for (int i = 0; i < exercises.Count; i++)
                {
                    var exercise = exercises[i];
                    var userAnswer = GetUserAnswer(submission.UserAnswers, i + 1);

                    if (userAnswer == exercise.CorrectAnswer)
                    {
                        correctCount++;
                    }
                    else
                    {
                        wrongAnswers.Add($"{i + 1}-{userAnswer ?? "N/A"}");
                    }
                }

                decimal score = Math.Round((correctCount * 100.0m / exercises.Count), 2);

                var result = new ExerciseResult
                {
                    UserId = submission.UserId,
                    LessonId = submission.LessonId,
                    TotalQuestions = exercises.Count,
                    CorrectAnswers = correctCount,
                    Score = score,
                    WrongAnswers = wrongAnswers.Any() ? string.Join(", ", wrongAnswers) : null,
                    CompletedDate = DateTime.UtcNow
                };

                _context.ExerciseResults.Add(result);
                await _context.SaveChangesAsync();

                var wrongQuestionsDetail = new List<object>();
                foreach (var exercise in exercises)
                {
                    var userAnswer = GetUserAnswer(submission.UserAnswers, exercise.OrderIndex);
                    if (userAnswer != exercise.CorrectAnswer)
                    {
                        wrongQuestionsDetail.Add(new
                        {
                            QuestionNumber = exercise.OrderIndex,
                            Question = exercise.Question,
                            Options = exercise.Options != null ?
                                JsonSerializer.Deserialize<string[]>(exercise.Options) : Array.Empty<string>(),
                            UserAnswer = userAnswer,
                            CorrectAnswer = exercise.CorrectAnswer,
                            Explanation = exercise.Explanation
                        });
                    }
                }

                return Ok(new
                {
                    success = true,
                    resultId = result.ResultId,
                    totalQuestions = result.TotalQuestions,
                    correctAnswers = result.CorrectAnswers,
                    score = result.Score,
                    wrongAnswersDetail = result.WrongAnswers,
                    wrongQuestions = wrongQuestionsDetail,
                    performance = score >= 90 ? "🎉 Xuất sắc!" :
                                 score >= 80 ? "👍 Giỏi!" :
                                 score >= 70 ? "😊 Khá!" :
                                 score >= 60 ? "✅ Đạt yêu cầu!" : "💪 Cần cố gắng thêm!"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = "Lỗi hệ thống: " + ex.Message });
            }
        }

        private string? GetUserAnswer(string userAnswers, int questionNumber)
        {
            if (string.IsNullOrEmpty(userAnswers)) return null;

            var pattern = $"{questionNumber}-";
            var startPos = userAnswers.IndexOf(pattern);

            if (startPos >= 0)
            {
                startPos += pattern.Length;
                var endPos = userAnswers.IndexOf(",", startPos);
                if (endPos == -1) endPos = userAnswers.Length;

                return userAnswers.Substring(startPos, endPos - startPos);
            }

            return null;
        }
    }

    public class ExerciseSubmission
    {
        public int UserId { get; set; }
        public int LessonId { get; set; }
        public string UserAnswers { get; set; } = string.Empty;
    }
}