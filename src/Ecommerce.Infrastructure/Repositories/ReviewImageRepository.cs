using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class ReviewImageRepository : GenericRepository<ReviewImage>, IReviewImageRepository
    {
        public ReviewImageRepository(EcommerceDbContext context) : base(context) { }
    }
}
