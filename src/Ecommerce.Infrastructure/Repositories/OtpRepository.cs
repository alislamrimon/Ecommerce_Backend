using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class OtpRepository : GenericRepository<Otp>, IOtpRepository
    {
        public OtpRepository(EcommerceDbContext context) : base(context) { }
    }
}
