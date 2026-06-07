using EnglishLearningPlatform.Data;
using EnglishLearningPlatform.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EnglishLearningPlatform.Services
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(string email, string password, string fullName, string phoneNumber = null, DateTime? dateOfBirth = null, string level = "beginner");
        Task<User> LoginAsync(string email, string password);
        Task<bool> IsAdminAsync(int userId);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<User> RegisterAsync(string email, string password, string fullName, string phoneNumber = null, DateTime? dateOfBirth = null, string level = "beginner")
        {
            // Sử dụng stored procedure trực tiếp
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_RegisterUser", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Password", password);
            command.Parameters.AddWithValue("@FullName", fullName);
            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Level", level);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserId = reader.GetInt32("UserId"),
                    Email = reader.GetString("Email"),
                    FullName = reader.GetString("FullName"),
                    PhoneNumber = reader.IsDBNull("PhoneNumber") ? null : reader.GetString("PhoneNumber"),
                    Avatar = reader.GetString("Avatar"),
                    DateOfBirth = reader.IsDBNull("DateOfBirth") ? null : reader.GetDateTime("DateOfBirth"),
                    Level = reader.GetString("Level"),
                    IsActive = reader.GetBoolean("IsActive"),
                    IsVerified = reader.GetBoolean("IsVerified"),
                    CreatedAt = reader.GetDateTime("CreatedAt")
                };
            }

            throw new Exception("Đăng ký thất bại");
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            // Sử dụng stored procedure trực tiếp
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_LoginUser", connection);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@Password", password);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    UserId = reader.GetInt32("UserId"),
                    Email = reader.GetString("Email"),
                    FullName = reader.GetString("FullName"),
                    PhoneNumber = reader.IsDBNull("PhoneNumber") ? null : reader.GetString("PhoneNumber"),
                    Avatar = reader.GetString("Avatar"),
                    DateOfBirth = reader.IsDBNull("DateOfBirth") ? null : reader.GetDateTime("DateOfBirth"),
                    Level = reader.GetString("Level"),
                    IsActive = reader.GetBoolean("IsActive"),
                    IsVerified = reader.GetBoolean("IsVerified"),
                    CreatedAt = reader.GetDateTime("CreatedAt")
                };
            }

            return null;
        }

        public async Task<bool> IsAdminAsync(int userId)
        {
            // Kiểm tra trong bảng UserRoles
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .AnyAsync(ur => ur.UserId == userId &&
                               (ur.Role.RoleName.ToLower() == "admin" || ur.Role.RoleName.ToLower() == "superadmin"));
        }
    }
}