using Taskr.Domain.Entities;

namespace Taskr.Infrastructure.Seeding.DataInitializers;

public static class CommentInitializer
{
    public static List<Comment> GetComments()
    {
        var baseDate = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc);

        return new List<Comment>
        {
            new()
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                TaskId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                AuthorId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Content = "Comment for first task",
                CreatedAt = baseDate
            },
            new()
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                TaskId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                AuthorId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Content = "Comment for second task",
                CreatedAt = baseDate
            }
        };
    }
}