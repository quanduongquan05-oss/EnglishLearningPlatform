using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnglishLearningPlatform.Models
{
    public class Vocabulary
    {
        [Key] // THÊM NÀY
        public int WordId { get; set; }

        [Required]
        public string Word { get; set; } = string.Empty;

        [Required]
        public string Meaning { get; set; } = string.Empty;

        public string? Pronunciation { get; set; }
        public string? Example { get; set; }
        public string? Category { get; set; }
        public string? AudioUrl { get; set; }
    }
}