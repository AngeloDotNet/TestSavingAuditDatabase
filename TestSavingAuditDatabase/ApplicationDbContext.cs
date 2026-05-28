using Microsoft.EntityFrameworkCore;
using TestSavingAuditDatabase.Entities;

namespace TestSavingAuditDatabase;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public virtual DbSet<Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.Id);

            entity.Property(u => u.Surname).HasMaxLength(200).IsRequired();
            entity.Property(u => u.Name).HasMaxLength(200).IsRequired();

            // Configure the Address property as a complex type (owned entity)
            // Riferimento: https://antondevtips.com/blog/new-features-in-dotnet-10-and-csharp-14

            // Configura la proprietà Address come un tipo complesso (entità posseduta) e serializzala come JSON (incluso il tipo Coordinates)
            entity.ComplexProperty(c => c.Address, c => c.ToJson());

            //entity.ComplexProperty(c => c.Address, address =>
            //{
            //    address.Property(a => a.Street).HasMaxLength(150).IsRequired();
            //    address.Property(a => a.City).HasMaxLength(100).IsRequired();
            //    address.Property(a => a.PostalCode).HasMaxLength(20).IsRequired();
            //    address.Property(a => a.Country).HasMaxLength(100).IsRequired();

            //    address.ComplexProperty(a => a.Coordinates, coordinates =>
            //    {
            //        coordinates.Property(c => c.Latitude).HasPrecision(9, 6);
            //        coordinates.Property(c => c.Longitude).HasPrecision(9, 6);
            //    });
            //});
        });
    }
}