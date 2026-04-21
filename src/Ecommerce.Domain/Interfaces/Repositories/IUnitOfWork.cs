namespace Ecommerce.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        IAddressBookRepository AddressBookRepository { get; }
        IAreaRepository AreaRepository { get; }
        ICartRepository CartRepository { get; }
        ICartItemRepository CartItemRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        ICategoryMetaRepository CategoryMetaRepository { get; }
        ICityRepository CityRepository { get; }
        IColorRepository ColorRepository { get; }
        ICredentialRepository CredentialRepository { get; }
        IDivisionRepository DivisionRepository { get; }
        IOfferRepository OfferRepository { get; }
        IOfferProductRepository OfferProductRepository { get; }
        IOfferRedemptionRepository OfferRedemptionRepository { get; }
        IOrderRepository OrderRepository { get; }
        IOrderItemRepository OrderItemRepository { get; }
        IOrderStatusLogRepository OrderStatusLogRepository { get; }
        IOtpRepository OtpRepository { get; }
        IProductRepository ProductRepository { get; }
        IProductImageRepository ProductImageRepository { get; }
        IProductVariantRepository ProductVariantRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IReviewImageRepository ReviewImageRepository { get; }
        ISizeRepository SizeRepository { get; }
        ISubCategoryRepository SubCategoryRepository { get; }
        IUserRepository UserRepository { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>Runs the delegate inside a single database transaction (same DbContext as repositories).</summary>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);
    }
}
