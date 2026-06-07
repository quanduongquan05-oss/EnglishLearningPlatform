using EnglishLearningPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace EnglishLearningPlatform.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            try
            {
                // Kiểm tra nếu đã có dữ liệu thì không seed lại
                if (context.Courses.Any())
                {
                    return; // Database đã được seed
                }

                // Tạo dữ liệu mẫu cho Courses
                var courses = new Course[]
                {
                    new Course
                    {
                        Title = "Tiếng Anh Giao Tiếp Cơ Bản",
                        Description = "Khóa học dành cho người mới bắt đầu học tiếng Anh, tập trung vào giao tiếp hàng ngày.",
                        Thumbnail = "/images/course-basic.jpg",
                        Level = "Beginner",
                        Duration = 1200,
                        Price = 0,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Course
                    {
                        Title = "Ngữ Pháp Nâng Cao",
                        Description = "Nắm vững ngữ pháp tiếng Anh từ cơ bản đến nâng cao với phương pháp học hiệu quả.",
                        Thumbnail = "/images/course-grammar.jpg",
                        Level = "Intermediate",
                        Duration = 1800,
                        Price = 299000,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                };

                context.Courses.AddRange(courses);
                context.SaveChanges();

                Console.WriteLine("Database seeded successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding database: {ex.Message}");
                // Không throw exception để ứng dụng vẫn chạy
            }
        }
    }
}