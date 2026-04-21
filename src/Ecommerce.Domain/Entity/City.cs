using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class City : Base
{
    [Key]
    public int CityId { get; set; }
    public int DivisionId { get; set; }
    public Division Division { get; set; }
    public string Name { get; set; }
    public decimal DeliveryCharge { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<Area> Areas { get; set; } = [];
}
