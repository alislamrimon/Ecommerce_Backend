using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class Offer : Base
{
    [Key]
    public int OfferId { get; set; }
    public string OfferCode { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public OfferDiscountTypeEnum DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal MaximumDiscountAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? UsageLimit { get; set; }
    public int? UsageLimitPerUser { get; set; }
    public int UsedCount { get; set; }
    public decimal? MinOrderAmount { get; set; }
    public int? MinQuantity { get; set; }
    public bool IsActive { get; set; }
    public bool IsPublic { get; set; }


    public ICollection<OfferProduct> OfferProducts { get; set; }
    public ICollection<OfferRedemption> OfferRedemptions { get; set; }
    public ICollection<CartItem> CartItems { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}
