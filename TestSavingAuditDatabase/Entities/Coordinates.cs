using System.ComponentModel.DataAnnotations.Schema;

namespace TestSavingAuditDatabase.Entities;

[ComplexType]
public class Coordinates
{
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}