using Microsoft.EntityFrameworkCore;
using Taskr.Infrastructure.Data;
using Taskr.Infrastructure.Seeding.DataInitializers;

namespace Taskr.Infrastructure.Seeding;

public static class DatabaseSeeder
{
    public static void SeedDatabase(TaskManagerDbContext context)
    {
        SeedUsers(context);
        SeedTasks(context);
        SeedComments(context);
        SeedAssignments(context);
    }

    public static async Task SeedDatabaseAsync(TaskManagerDbContext context, CancellationToken cancellationToken = default)
    {
        await SeedUsersAsync(context, cancellationToken);
        await SeedTasksAsync(context, cancellationToken);
        await SeedCommentsAsync(context, cancellationToken);
        await SeedAssignmentsAsync(context, cancellationToken);
    }

    #region Users

    private static void SeedUsers(TaskManagerDbContext context)
    {
        if (context.Users.Any()) return;

        var users = UserInitializer.GetUsers();
        context.Users.AddRange(users);
        context.SaveChanges();
    }

    private static async Task SeedUsersAsync(TaskManagerDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(cancellationToken)) return;

        var users = UserInitializer.GetUsers();
        context.Users.AddRange(users);
        await context.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Tasks

    private static void SeedTasks(TaskManagerDbContext context)
    {
        if (context.Tasks.Any()) return;

        var tasks = TaskInitializer.GetTasks();
        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }

    private static async Task SeedTasksAsync(TaskManagerDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Tasks.AnyAsync(cancellationToken)) return;

        var tasks = TaskInitializer.GetTasks();
        context.Tasks.AddRange(tasks);
        await context.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Comments

    private static void SeedComments(TaskManagerDbContext context)
    {
        if (context.Comments.Any()) return;

        var comments = CommentInitializer.GetComments();
        context.Comments.AddRange(comments);
        context.SaveChanges();
    }

    private static async Task SeedCommentsAsync(TaskManagerDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Comments.AnyAsync(cancellationToken)) return;

        var comments = CommentInitializer.GetComments();
        context.Comments.AddRange(comments);
        await context.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Assignments

    private static void SeedAssignments(TaskManagerDbContext context)
    {
        if (context.TaskAssignments.Any()) return;

        var assignments = TaskAssignmentInitializer.GetAssignments();
        context.TaskAssignments.AddRange(assignments);
        context.SaveChanges();
    }

    private static async Task SeedAssignmentsAsync(TaskManagerDbContext context, CancellationToken cancellationToken)
    {
        if (await context.TaskAssignments.AnyAsync(cancellationToken)) return;

        var assignments = TaskAssignmentInitializer.GetAssignments();
        context.TaskAssignments.AddRange(assignments);
        await context.SaveChangesAsync(cancellationToken);
    }

    #endregion
}
