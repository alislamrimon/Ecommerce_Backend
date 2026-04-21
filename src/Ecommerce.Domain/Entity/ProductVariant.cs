using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class ProductVariant : Base
{
    [Key]
    public int ProductVariantId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int? ColorId { get; set; }
    public Color Color { get; set; }
    public int? SizeId { get; set; }
    public Size Size { get; set; }
    public string Image { get; set; }
    public int StockQuantity { get; set; }
    public int TotalSale { get; set; }


    public ICollection<CartItem> CartItems { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}
