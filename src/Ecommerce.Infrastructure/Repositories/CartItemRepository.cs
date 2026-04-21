using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class CartItemRepository : GenericRepository<CartItem>, ICartItemRepository
    {
        public CartItemRepository(EcommerceDbContext context) : base(context) { }
    }
}
