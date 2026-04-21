namespace Ecommerce.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {


        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>Runs the delegate inside a single database transaction (same DbContext as repositories).</summary>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);
    }
}
