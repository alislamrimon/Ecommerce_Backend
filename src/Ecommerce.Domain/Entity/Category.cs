using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class Category : Base
{
    [Key]
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string Image { get; set; }


    public ICollection<CategoryMeta> Metas { get; set; }
    public ICollection<SubCategory> SubCategories { get; set; }
}
