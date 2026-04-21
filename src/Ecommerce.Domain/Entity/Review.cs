using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entity;

public class Review : Base
{
    [Key]
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int? OrderId { get; set; }
    public Order Order { get; set; }
    public int? ProductId { get; set; }
    public Product Product { get; set; }
    public int? ParentReviewId { get; set; }
    public Review ParentReview { get; set; }
    public int? Rating { get; set; }
    public string Comment { get; set; }
    public bool IsActive { get; set; }


    public ICollection<ReviewImage> Images { get; set; }
    public ICollection<Review> ChildReviews { get; set; }
}
