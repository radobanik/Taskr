using Taskr.Domain.Entities;
using Taskr.Domain.Enums;

namespace Taskr.Infrastructure.Seeding.DataInitializers;

public static class UserInitializer
{
    public static List<User> GetUsers()
    {
        var baseDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var password = "password";
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

        return new List<User>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Role = UserRole.User,
                PasswordHash = passwordHash,
                CreatedAt = baseDate
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Role = UserRole.Admin,
                PasswordHash = passwordHash,
                CreatedAt = baseDate
            }
        };
    }
}
