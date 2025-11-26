using Taskr.Domain.Entities;

namespace Taskr.Infrastructure.Seeding.DataInitializers;

public static class TaskAssignmentInitializer
{
    public static List<TaskAssignment> GetAssignments()
    {
        var baseDate = new DateTime(2024, 1, 4, 0, 0, 0, DateTimeKind.Utc);

        return new List<TaskAssignment>
        {
            new()
            {
                Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                TaskId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                UserId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                AssignedAt = baseDate
            },
            new()
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                TaskId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                UserId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                AssignedAt = baseDate
            }
        };
    }
}