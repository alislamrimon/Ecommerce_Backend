using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entity;

public class Size : Base
{
    [Key]
    public int SizeId { get; set; }
    public string Name { get; set; }

    public ICollection<ProductVariant> ProductVariants { get; set; }
}
