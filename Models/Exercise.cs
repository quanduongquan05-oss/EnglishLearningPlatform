using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningPlatform.Models
{
    public class Exercise
    {
        [Key]
        public int ExerciseId { get; set; }

        public int LessonId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Question { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(MAX)")]
        public string? Options { get; set; } // JSON array

        [StringLength(10)]
        public string? CorrectAnswer { get; set; }

        [StringLength(500)]
        public string? Explanation { get; set; }

        public int OrderIndex { get; set; }

        [ForeignKey("LessonId")]
        public virtual Lesson Lesson { get; set; } = null!;
        public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
    }
}
