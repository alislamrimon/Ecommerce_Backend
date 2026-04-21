using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class Product : Base
{
    [Key]
    public int ProductId { get; set; }
    public int SubCategoryId { get; set; }
    public SubCategory SubCategory { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string ShortDescription { get; set; }
    public string Description { get; set; }
    public string AdditionalInformation { get; set; }
    public int StockQuantity { get; set; }
    public int TotalSale { get; set; }
    public bool IsAdvancePaymentRequired { get; set; }
    public bool IsAdvancePaymentInPercentage { get; set; }
    public decimal? AdvancePaymentValue { get; set; }
    public ProductVariantTypeEnum VariantType { get; set; }


    public ICollection<ProductImage> Images { get; set; }
    public ICollection<ProductVariant> Variants { get; set; }
    public ICollection<CartItem> CartItems { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public ICollection<OfferProduct> Offers { get; set; }
    public ICollection<OfferRedemption> OfferRedemptions { get; set; }
}
