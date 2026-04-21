using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entity;

public class Area : Base
{
    [Key]
    public int AreaId { get; set; }
    public int CityId { get; set; }
    public City City { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<AddressBook> AddressBooks { get; set; }
    public ICollection<Order> Orders { get; set; }
}
