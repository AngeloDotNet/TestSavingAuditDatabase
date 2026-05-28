using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TestSavingAuditDatabase.Entities.Interfaces;
using TestSavingAuditDatabase.Services;

namespace TestSavingAuditDatabase.Interceptors;

internal sealed class AuditSaveChangesInterceptor(ICurrentUserService currentUserService) : SaveChangesInterceptor
{
    private readonly ICurrentUserService currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var dbContext = eventData.Context;

        if (dbContext is not null)
        {
            SetAuditableProperties(dbContext, currentUserService);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void SetAuditableProperties(DbContext dbContext, ICurrentUserService currentUserService)
    {
        var utcNow = DateTime.UtcNow;
        var userName = currentUserService.UserName ?? "System";

        var entities = dbContext.ChangeTracker.Entries<IAuditable>();

        foreach (var entityEntry in entities)
        {
            if (entityEntry.Entity is IAuditable auditable)
            {
                if (entityEntry.State is EntityState.Added)
                {
                    entityEntry.Property(p => p.CreatedAt).CurrentValue = utcNow;
                    entityEntry.Property(p => p.CreatedBy).CurrentValue = userName;
                }

                if (entityEntry.State is EntityState.Modified)
                {
                    entityEntry.Property(p => p.UpdatedAt).CurrentValue = utcNow;
                    entityEntry.Property(p => p.UpdatedBy).CurrentValue = userName;
                }
            }
        }
    }
}