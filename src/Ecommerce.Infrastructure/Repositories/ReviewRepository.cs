using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(EcommerceDbContext context) : base(context) { }
    }
}
