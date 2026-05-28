using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TestSavingAuditDatabase.Entities.Interfaces;
using TestSavingAuditDatabase.Services;

namespace TestSavingAuditDatabase.Interceptors;

public sealed class SoftDeleteInterceptor(ICurrentUserService currentUserService) : SaveChangesInterceptor
{
    private readonly ICurrentUserService currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        DbContext? context = eventData.Context;

        if (context is null)
        {
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        var utcNow = DateTime.UtcNow;
        var userName = currentUserService.UserName ?? "System";

        var entries = context.ChangeTracker.Entries<ISoftDeletable>()
            .Where(e => e.State == EntityState.Deleted);

        foreach (var entityEntry in entries)
        {
            if (entityEntry.Entity is ISoftDeletable softDeletable)
            {
                if (entityEntry.Entity is ISoftDeletable && entityEntry.State is EntityState.Deleted)
                {
                    entityEntry.State = EntityState.Modified;
                    entityEntry.Property(p => p.IsDeleted).CurrentValue = true;
                    entityEntry.Property(p => p.DeletedAt).CurrentValue = utcNow;
                    entityEntry.Property(p => p.DeletedBy).CurrentValue = userName;
                }
            }
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}