using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class CartItem : Base
{
    [Key]
    public int CartItemId { get; set; }
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int? ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; }
    public int? OfferId { get; set; }
    public Offer Offer { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
}
