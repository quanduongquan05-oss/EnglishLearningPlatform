using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningPlatform.Models
{
    [Table("UserAnswers")]
    public class UserAnswer
    {
        [Key]
        public int AnswerId { get; set; }

        public int UserId { get; set; }
        public int ExerciseId { get; set; }

        [StringLength(10)]
        public string? SelectedAnswer { get; set; } // SỬA: UserAnswer -> SelectedAnswer

        public bool? IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("ExerciseId")]
        public virtual Exercise Exercise { get; set; } = null!;
    }
}