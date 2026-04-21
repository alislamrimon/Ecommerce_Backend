using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entity;

public class ReviewImage : Base
{
    [Key]
    public int ReviewImageId { get; set; }
    public int ReviewId { get; set; }
    public Review Review { get; set; }
    public string Image { get; set; }
}
