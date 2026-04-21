using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class OfferRedemptionRepository : GenericRepository<OfferRedemption>, IOfferRedemptionRepository
    {
        public OfferRedemptionRepository(EcommerceDbContext context) : base(context) { }
    }
}
