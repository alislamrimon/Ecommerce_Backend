using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class CategoryMetaRepository : GenericRepository<CategoryMeta>, ICategoryMetaRepository
    {
        public CategoryMetaRepository(EcommerceDbContext context) : base(context) { }
    }
}
