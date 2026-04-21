using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class Division : Base
{
    [Key]
    public int DivisionId { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<City> Cities { get; set; }
}
