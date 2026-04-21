using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class OfferProductRepository : GenericRepository<OfferProduct>, IOfferProductRepository
    {
        public OfferProductRepository(EcommerceDbContext context) : base(context) { }
    }
}
