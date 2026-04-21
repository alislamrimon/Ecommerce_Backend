using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class ProductImage : Base
{
    [Key]
    public int ImageId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public string Image { get; set; }
    public string Tag { get; set; }
}
