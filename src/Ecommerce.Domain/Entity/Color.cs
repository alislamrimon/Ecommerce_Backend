using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entity;

public class Color : Base
{
    [Key]
    public int ColorId { get; set; }
    public string Name { get; set; }

    public ICollection<ProductVariant> ProductVariants { get; set; } = [];
}
