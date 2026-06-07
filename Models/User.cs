using System.ComponentModel.DataAnnotations;

namespace EnglishLearningPlatform.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        [MaxLength(500)]
        public string Avatar { get; set; } = "/images/default-avatar.png";

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        public string Level { get; set; } = "beginner";

        public bool IsActive { get; set; } = true;

        public bool IsVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<UserCourse> UserCourses { get; set; }
        public virtual ICollection<UserProgress> UserProgress { get; set; }
        public virtual ICollection<UserAnswer> UserAnswers { get; set; }
        public virtual ICollection<PronunciationRecord> PronunciationRecords { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }
        public virtual AdminUser AdminUser { get; set; }
    }
}