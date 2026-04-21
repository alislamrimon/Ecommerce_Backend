using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class Credential : Base
{
    [Key]
    public int CredentialId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string Password { get; set; } = string.Empty;
    public bool IsCurrentPassword { get; set; }
}
