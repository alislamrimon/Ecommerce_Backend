using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class OfferRedemption
{
    [Key]
    public int OfferRedemptionId { get; set; }
    public int OfferId { get; set; }
    public Offer Offer { get; set; }
    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; }
    public int? UserId { get; set; }
    public User User { get; set; }
    public string OfferCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public int? ProductId { get; set; }
    public Product Product { get; set; }
    public DateTime RedeemedAt { get; set; }
}
