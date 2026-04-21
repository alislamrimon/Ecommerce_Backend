using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class OrderStatusLogRepository : GenericRepository<OrderStatusLog>, IOrderStatusLogRepository
    {
        public OrderStatusLogRepository(EcommerceDbContext context) : base(context) { }
    }
}
