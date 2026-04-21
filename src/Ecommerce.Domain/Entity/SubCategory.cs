using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class SubCategory : Base
{
    [Key]
    public int SubCategoryId { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public string Name { get; set; }
    public string Image { get; set; }


    public ICollection<Product> Products { get; set; }
}
