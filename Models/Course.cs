using System.ComponentModel.DataAnnotations;

namespace EnglishLearningPlatform.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(500)]
        public string Thumbnail { get; set; }

        [MaxLength(50)]
        public string Level { get; set; }

        public int? Duration { get; set; }

        public decimal Price { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public bool IsFree { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Lesson> Lessons { get; set; }
        public virtual ICollection<UserCourse> UserCourses { get; set; }
    }
}