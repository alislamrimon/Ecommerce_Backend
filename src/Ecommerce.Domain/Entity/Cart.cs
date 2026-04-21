using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class Cart : Base
{
    [Key]
    public int CartId { get; set; }
    public int? UserId { get; set; }
    public User User { get; set; }
    public int? AddressId { get; set; }
    public AddressBook Address { get; set; }
    public DeliveryTypeEnum DeliveryType { get; set; }


    public ICollection<CartItem> Items { get; set; } = [];
}
