using System.ComponentModel.DataAnnotations.Schema;

namespace TestSavingAuditDatabase.Entities;

[ComplexType]
public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public Coordinates Coordinates { get; set; } = new Coordinates();
}