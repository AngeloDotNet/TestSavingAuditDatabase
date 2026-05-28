
using Microsoft.EntityFrameworkCore;
using TestSavingAuditDatabase.DependencyInjection;
using TestSavingAuditDatabase.DTOs;
using TestSavingAuditDatabase.Entities;
using TestSavingAuditDatabase.Interceptors;
using TestSavingAuditDatabase.Services;

namespace TestSavingAuditDatabase;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

        builder.Services.AddOpenApi();
        builder.Services.AddScoped<AuditSaveChangesInterceptor>();

        builder.Services.AddScoped<SoftDeleteInterceptor>();
        builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            options = ServiceCollectionExtensions.ConfigureSQLServer(options, sp, connectionString);

            //options.UseSqlServer(connectionString)
            //	.AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>())
            //	.AddInterceptors(sp.GetRequiredService<SoftDeleteInterceptor>());
        });

        var app = builder.Build();
        app.UseHttpsRedirection();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", $"{app.Environment.ApplicationName} v1"));
        }

        app.MapGet("/customers", async (ApplicationDbContext dbContext) =>
        {
            var customers = await dbContext.Customers.ToListAsync();
            return Results.Ok(customers);
        });

        app.MapGet("/customers/{id}", async (ApplicationDbContext dbContext, Guid id) =>
        {
            var customer = await dbContext.Customers.FindAsync(id);

            if (customer == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(customer);
        });

        app.MapPost("/customers", async (ApplicationDbContext dbContext, CustomerDto customer) =>
        {
            //var entity = new Customer
            //{
            //    Id = customer.Id,
            //    Surname = customer.Surname,
            //    Name = customer.Name,
            //    Address = new Address
            //    {
            //        Street = customer.Address.Street,
            //        City = customer.Address.City,
            //        PostalCode = customer.Address.PostalCode,
            //        Country = customer.Address.Country,
            //        Coordinates = new Coordinates
            //        {
            //            Latitude = customer.Address.Coordinates.Latitude,
            //            Longitude = customer.Address.Coordinates.Longitude
            //        }
            //    }
            //};

            var entity = Customer.FromDto(customer);

            dbContext.Customers.Add(entity);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/customers/{customer.Id}", customer);
        });

        app.MapPut("/customers/{id}", async (ApplicationDbContext dbContext, Guid id, CustomerDto customer) =>
        {
            var existingCustomer = await dbContext.Customers.FindAsync(id);

            if (existingCustomer == null)
            {
                return Results.NotFound();
            }

            //existingCustomer.Surname = customer.Surname;
            //existingCustomer.Name = customer.Name;
            //existingCustomer.Address = new Address
            //{
            //    Street = customer.Address.Street,
            //    City = customer.Address.City,
            //    PostalCode = customer.Address.PostalCode,
            //    Country = customer.Address.Country,
            //    Coordinates = new Coordinates
            //    {
            //        Latitude = customer.Address.Coordinates.Latitude,
            //        Longitude = customer.Address.Coordinates.Longitude
            //    }
            //};

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        app.MapDelete("/customers/{id}", async (ApplicationDbContext dbContext, Guid id) =>
        {
            var customer = await dbContext.Customers.FindAsync(id);

            if (customer == null)
            {
                return Results.NotFound();
            }

            dbContext.Customers.Remove(customer);
            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        app.Run();
    }
}
