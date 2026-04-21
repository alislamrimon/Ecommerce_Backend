using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;
public class User : Base
{
    [Key]
    public int UserId { get; set; }
    public Guid UserGuid { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public UserTypeEnum UserType { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsRegister { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }


    public ICollection<Credential> Credentials { get; set; }
    public ICollection<Otp> Otps { get; set; }
    public ICollection<AddressBook> AddressBooks { get; set; }
    public Cart Cart { get; set; }
    public ICollection<Order> Orders { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public ICollection<OfferRedemption> OfferRedemptions { get; set; }
}
