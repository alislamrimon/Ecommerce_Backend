using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class Order : Base
{
    [Key]
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int? AreaId { get; set; }
    public Area Area { get; set; }
    public DeliveryTypeEnum DeliveryType { get; set; }
    public string Address { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    public OrderStatusTypeEnum OrderStatus { get; set; }
    public DeliveryStatusTypeEnum DeliveryStatus { get; set; }


    public ICollection<OrderItem> Items { get; set; }
    public ICollection<OrderStatusLog> OrderStatusLogs { get; set; }
    public ICollection<Review> Reviews { get; set; }    
}
