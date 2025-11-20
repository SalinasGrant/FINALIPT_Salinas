using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Carwash.Domain;

public class WashRecord
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string ServiceType { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public DateTime WashedAt { get; set; } = DateTime.Now;
}