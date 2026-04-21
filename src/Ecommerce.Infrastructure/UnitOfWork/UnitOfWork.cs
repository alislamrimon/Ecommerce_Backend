using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;
using Ecommerce.Infrastructure.Repositories;

namespace Ecommerce.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EcommerceDbContext _context;

        private IAddressBookRepository _addressBookRepository;
        private IAreaRepository _areaRepository;
        private ICartRepository _cartRepository;
        private ICartItemRepository _cartItemRepository;
        private ICategoryRepository _categoryRepository;
        private ICategoryMetaRepository _categoryMetaRepository;
        private ICityRepository _cityRepository;
        private IColorRepository _colorRepository;
        private ICredentialRepository _credentialRepository;
        private IDivisionRepository _divisionRepository;
        private IOfferRepository _offerRepository;
        private IOfferProductRepository _offerProductRepository;
        private IOfferRedemptionRepository _offerRedemptionRepository;
        private IOrderRepository _orderRepository;
        private IOrderItemRepository _orderItemRepository;
        private IOrderStatusLogRepository _orderStatusLogRepository;
        private IOtpRepository _otpRepository;
        private IProductRepository _productRepository;
        private IProductImageRepository _productImageRepository;
        private IProductVariantRepository _productVariantRepository;
        private IReviewRepository _reviewRepository;
        private IReviewImageRepository _reviewImageRepository;
        private ISizeRepository _sizeRepository;
        private ISubCategoryRepository _subCategoryRepository;
        private IUserRepository _userRepository;

        public UnitOfWork(EcommerceDbContext context)
        {
            _context = context;
        }

        public IAddressBookRepository AddressBookRepository =>
            _addressBookRepository ??= new AddressBookRepository(_context);

        public IAreaRepository AreaRepository =>
            _areaRepository ??= new AreaRepository(_context);

        public ICartRepository CartRepository =>
            _cartRepository ??= new CartRepository(_context);

        public ICartItemRepository CartItemRepository =>
            _cartItemRepository ??= new CartItemRepository(_context);

        public ICategoryRepository CategoryRepository =>
            _categoryRepository ??= new CategoryRepository(_context);

        public ICategoryMetaRepository CategoryMetaRepository =>
            _categoryMetaRepository ??= new CategoryMetaRepository(_context);

        public ICityRepository CityRepository =>
            _cityRepository ??= new CityRepository(_context);

        public IColorRepository ColorRepository =>
            _colorRepository ??= new ColorRepository(_context);

        public ICredentialRepository CredentialRepository =>
            _credentialRepository ??= new CredentialRepository(_context);

        public IDivisionRepository DivisionRepository =>
            _divisionRepository ??= new DivisionRepository(_context);

        public IOfferRepository OfferRepository =>
            _offerRepository ??= new OfferRepository(_context);

        public IOfferProductRepository OfferProductRepository =>
            _offerProductRepository ??= new OfferProductRepository(_context);

        public IOfferRedemptionRepository OfferRedemptionRepository =>
            _offerRedemptionRepository ??= new OfferRedemptionRepository(_context);

        public IOrderRepository OrderRepository =>
            _orderRepository ??= new OrderRepository(_context);

        public IOrderItemRepository OrderItemRepository =>
            _orderItemRepository ??= new OrderItemRepository(_context);

        public IOrderStatusLogRepository OrderStatusLogRepository =>
            _orderStatusLogRepository ??= new OrderStatusLogRepository(_context);

        public IOtpRepository OtpRepository =>
            _otpRepository ??= new OtpRepository(_context);

        public IProductRepository ProductRepository =>
            _productRepository ??= new ProductRepository(_context);

        public IProductImageRepository ProductImageRepository =>
            _productImageRepository ??= new ProductImageRepository(_context);

        public IProductVariantRepository ProductVariantRepository =>
            _productVariantRepository ??= new ProductVariantRepository(_context);

        public IReviewRepository ReviewRepository =>
            _reviewRepository ??= new ReviewRepository(_context);

        public IReviewImageRepository ReviewImageRepository =>
            _reviewImageRepository ??= new ReviewImageRepository(_context);

        public ISizeRepository SizeRepository =>
            _sizeRepository ??= new SizeRepository(_context);

        public ISubCategoryRepository SubCategoryRepository =>
            _subCategoryRepository ??= new SubCategoryRepository(_context);

        public IUserRepository UserRepository =>
            _userRepository ??= new UserRepository(_context);

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            _context.SaveChangesAsync(cancellationToken);

        public async Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await action();
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
