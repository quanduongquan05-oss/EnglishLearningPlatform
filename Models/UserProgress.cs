using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningPlatform.Models
{
    [Table("UserProgress")]
    public class UserProgress
    {
        [Key]
        public int ProgressId { get; set; }

        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int LessonId { get; set; }

        public bool Completed { get; set; }
        public int? Score { get; set; }
        public int? TimeSpent { get; set; }
        public DateTime LastAccessed { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; } = null!;

        [ForeignKey("LessonId")]
        public virtual Lesson Lesson { get; set; } = null!;
    }
}