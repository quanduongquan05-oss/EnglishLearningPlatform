using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningPlatform.Models
{
    [Table("Lessons")]
    public class Lesson
    {
        [Key]
        public int LessonId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(MAX)")]
        public string? Content { get; set; }

        [StringLength(500)]
        public string? VideoUrl { get; set; }

        public int Duration { get; set; } // in minutes

        public int OrderIndex { get; set; }

        public bool IsFree { get; set; }

        // Navigation properties
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; } = null!;
        public virtual ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}