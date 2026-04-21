using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class AddressBook : Base
{
    [Key]
    public int AddressId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public AddressTypeEnum AddressType { get; set; }
    public int AreaId { get; set; }
    public Area Area { get; set; }
    public string Address { get; set; }
    public string Latitude { get; set; }
    public string Longitude { get; set; }
    public bool IsDefault { get; set; }
    public bool IsDeleted { get; set; }


    public Cart Cart { get; set; }
}
