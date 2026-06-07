using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningPlatform.Models
{
    [Table("PronunciationRecords")]
    public class PronunciationRecord
    {
        [Key]
        public int RecordId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(500)]
        public string UserInput { get; set; } = string.Empty;

        public int? Score { get; set; }

        [StringLength(1000)]
        public string? Feedback { get; set; }

        [StringLength(500)]
        public string? AudioUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}