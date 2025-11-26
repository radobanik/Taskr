using Taskr.Domain.Entities;
using Taskr.Domain.Enums;
using TaskStatus = Taskr.Domain.Enums.TaskStatus;

namespace Taskr.Infrastructure.Seeding.DataInitializers;

public static class TaskInitializer
{
    public static List<TaskItem> GetTasks()
    {
        var baseDate = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc);

        return new List<TaskItem>
        {
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Title = "First Task",
                Description = "This is the first task",
                Status = TaskStatus.InProgress,
                Priority = TaskPriority.Medium,
                CreatedById = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                CreatedAt = baseDate
            },
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Title = "Second Task",
                Description = "This is the second task",
                Status = TaskStatus.Todo,
                Priority = TaskPriority.High,
                CreatedById = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                CreatedAt = baseDate
            }
        };
    }
}