using EnglishLearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishLearningPlatform.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets cho các bảng
        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<UserCourse> UserCourses { get; set; }
        public DbSet<UserProgress> UserProgress { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }
        public DbSet<PronunciationRecord> PronunciationRecords { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }

        // THÊM DÒNG NÀY - DbSet cho ExerciseResult
        public DbSet<ExerciseResult> ExerciseResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình các mối quan hệ
            modelBuilder.Entity<UserRole>()
                .HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique();

            modelBuilder.Entity<AdminUser>()
                .HasIndex(au => au.UserId)
                .IsUnique();
        }
    }
}