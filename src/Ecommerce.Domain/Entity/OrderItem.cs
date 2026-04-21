using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class OrderItem : Base
{
    [Key]
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int? ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; }
    public int? OfferId { get; set; }
    public Offer Offer { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public OfferRedemption OfferRedemption { get; set; }
}
