using Ecommerce.Domain.Entity;
using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;

namespace Ecommerce.Infrastructure.Repositories
{
    public class AddressBookRepository : GenericRepository<AddressBook>, IAddressBookRepository
    {
        public AddressBookRepository(EcommerceDbContext context) : base(context) { }
    }
}
