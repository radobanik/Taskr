using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Taskr.Domain.Entities;
using Taskr.Domain.Interfaces;
using Taskr.Infrastructure.Data;

namespace Taskr.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private IDbContextTransaction? _transaction;

    private readonly ILogger<UnitOfWork> _logger;
    private readonly TaskManagerDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public UnitOfWork(
        ILogger<UnitOfWork> logger,
        TaskManagerDbContext context,
        ICurrentUserService currentUserService)
    {
        _logger = logger;
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditLogs = await CaptureAuditLogs();

        UpdateTimestamps();
        var result = await _context.SaveChangesAsync(cancellationToken);

        if (auditLogs.Any())
        {
            await SaveAuditLogs(auditLogs, cancellationToken);
        }

        return result;
    }
    
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await SaveChangesAsync();
            await _transaction?.CommitAsync()!;
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        await _transaction?.RollbackAsync()!;
        _transaction?.Dispose();
        _transaction = null;
    }

    private void UpdateTimestamps()
    {
        var entries = _context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            var time = DateTime.UtcNow;

            if (entry.State == EntityState.Added && entry.Properties.Any(p => p.Metadata.Name == "CreatedAt"))
            {
                entry.Property("CreatedAt").CurrentValue = time;
            }

            if (entry.State == EntityState.Modified && entry.Properties.Any(p => p.Metadata.Name == "UpdatedAt"))
            {
                entry.Property("UpdatedAt").CurrentValue = time;
            }
        }
    }

    private async Task<List<AuditLog>> CaptureAuditLogs()
    {
        var auditLogs = new List<AuditLog>();
        var timestamp = DateTime.UtcNow;
        var userId = _currentUserService.UserId;
        var userName = _currentUserService.Email ?? "System";

        var entries = _context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added ||
                        e.State == EntityState.Modified ||
                        e.State == EntityState.Deleted)
            .Where(e => e.Entity.GetType() != typeof(AuditLog))
            .ToList();

        foreach (var entry in entries)
        {
            var entityName = entry.Entity.GetType().Name;
            var tableName = entry.Metadata.GetTableName();
            var action = entry.State.ToString();

            var entityId = Guid.Empty;
            var idProperty = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id");
            if (idProperty != null && idProperty.CurrentValue != null)
            {
                entityId = (Guid)idProperty.CurrentValue;
            }

            if (entry.State == EntityState.Added)
            {
                foreach (var prop in entry.Properties.Where(p => p.Metadata.Name != "Id"))
                {
                    var newValue = prop.CurrentValue?.ToString();

                    if (string.IsNullOrEmpty(newValue))
                        continue;

                    auditLogs.Add(new AuditLog
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = timestamp,
                        EntityName = entityName,
                        EntityId = entityId,
                        Action = action,
                        UserId = userId,
                        UserName = userName,
                        PropertyName = prop.Metadata.Name,
                        OldValue = null,
                        NewValue = TruncateValue(newValue),
                        TableName = tableName
                    });
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                foreach (var prop in entry.Properties.Where(p => p.IsModified))
                {
                    var oldValue = prop.OriginalValue?.ToString();
                    var newValue = prop.CurrentValue?.ToString();

                    auditLogs.Add(new AuditLog
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = timestamp,
                        EntityName = entityName,
                        EntityId = entityId,
                        Action = action,
                        UserId = userId,
                        UserName = userName,
                        PropertyName = prop.Metadata.Name,
                        OldValue = TruncateValue(oldValue),
                        NewValue = TruncateValue(newValue),
                        TableName = tableName
                    });
                }
            }
            else if (entry.State == EntityState.Deleted)
            {
                foreach (var prop in entry.Properties.Where(p => p.Metadata.Name != "Id"))
                {
                    var oldValue = prop.OriginalValue?.ToString();

                    if (string.IsNullOrEmpty(oldValue))
                        continue;

                    auditLogs.Add(new AuditLog
                    {
                        Id = Guid.NewGuid(),
                        Timestamp = timestamp,
                        EntityName = entityName,
                        EntityId = entityId,
                        Action = action,
                        UserId = userId,
                        UserName = userName,
                        PropertyName = prop.Metadata.Name,
                        OldValue = TruncateValue(oldValue),
                        NewValue = null,
                        TableName = tableName
                    });
                }
            }

            _logger.LogInformation(
                "[Audit] Entity: {Entity}, EntityId: {EntityId}, Action: {Action}, User: {User}, Time: {Time}",
                entityName, entityId, action, userName, timestamp);
        }

        return auditLogs;
    }

    private async Task SaveAuditLogs(List<AuditLog> auditLogs, CancellationToken cancellationToken)
    {
        try
        {
            await _context.AuditLogs.AddRangeAsync(auditLogs, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save audit logs");
        }
    }

    private static string? TruncateValue(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value.Length > 500 ? value.Substring(0, 497) + "..." : value;
    }
}