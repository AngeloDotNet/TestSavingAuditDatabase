namespace TestSavingAuditDatabase.DTOs;

public class CustomerDto
{
    public Guid Id { get; set; }
    public string Surname { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AddressDto Address { get; set; } = default!;

    public static CustomerDto FromEntity(Entities.Customer entity)
    {
        return new CustomerDto
        {
            Id = entity.Id,
            Surname = entity.Surname,
            Name = entity.Name,
            Address = new AddressDto
            {
                Street = entity.Address.Street,
                City = entity.Address.City,
                PostalCode = entity.Address.PostalCode,
                Country = entity.Address.Country,
                Coordinates = new CoordinatesDto
                {
                    Latitude = entity.Address.Coordinates.Latitude,
                    Longitude = entity.Address.Coordinates.Longitude
                }
            }
        };
    }
}