using Microsoft.EntityFrameworkCore;
using TestSavingAuditDatabase.Interceptors;

namespace TestSavingAuditDatabase.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static DbContextOptionsBuilder ConfigureSQLServer(this DbContextOptionsBuilder optionsBuilder, IServiceProvider sp, string connectionString)
    {
        return optionsBuilder
            .UseSqlServer(connectionString)
            .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>())
            .AddInterceptors(sp.GetRequiredService<SoftDeleteInterceptor>());
    }
}