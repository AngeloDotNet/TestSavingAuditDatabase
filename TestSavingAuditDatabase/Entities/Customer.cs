using TestSavingAuditDatabase.DTOs;
using TestSavingAuditDatabase.Entities.Interfaces;

namespace TestSavingAuditDatabase.Entities;

public class Customer : IEntity<Guid>
{
    public Guid Id { get; set; }
    public string Surname { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Address Address { get; set; } = new Address();
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    public static Customer FromDto(CustomerDto dto)
    {
        return new Customer
        {
            Id = dto.Id,
            Surname = dto.Surname,
            Name = dto.Name,
            Address = new Address
            {
                Street = dto.Address.Street,
                City = dto.Address.City,
                PostalCode = dto.Address.PostalCode,
                Country = dto.Address.Country,
                Coordinates = new Coordinates
                {
                    Latitude = dto.Address.Coordinates.Latitude,
                    Longitude = dto.Address.Coordinates.Longitude
                }
            }
        };
    }
}