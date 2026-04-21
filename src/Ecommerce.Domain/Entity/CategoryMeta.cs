using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class CategoryMeta
{
    [Key]
    public int MetaId { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public string Title { get; set; }
    public string Keyword { get; set; }
    public string Description { get; set; }
}
