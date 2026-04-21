using System.ComponentModel.DataAnnotations;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Domain.Entity;

public class Otp
{
    [Key]
    public int OtpId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public string Code { get; set; }
    public string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public DateTime CreatedAt { get; set; }
    public OtpPurposeEnum Purpose { get; set; }
}
