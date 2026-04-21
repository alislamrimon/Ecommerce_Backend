using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entity;

public class OfferProduct : Base
{
    [Key]
    public int OfferProductId { get; set; }
    public int OfferId { get; set; }
    public Offer Offer { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
}
