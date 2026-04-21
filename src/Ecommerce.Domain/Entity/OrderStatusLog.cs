using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class OrderStatusLog
{
    [Key]
    public int StatusId { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public OrderStatusTypeEnum OrderStatus { get; set; }
    public DateTime StatusUpdateDate { get; set; }
    public int CreatedBy { get; set; }
    public User User { get; set; }
}
