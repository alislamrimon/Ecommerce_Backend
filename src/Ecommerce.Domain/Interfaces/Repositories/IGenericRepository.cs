using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Ecommerce.Domain.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        DbSet<T> All();
        Task<T> GetById(int id);
        Task<T> Add(T entity);
        Task<bool> Delete(int id);
        Task<bool> Upsert(T entity);
        Task<T> Update(T entity);
        Task<List<T>> Find(Expression<Func<T, bool>> predicate);
        Task<T> FindOneAsync(Expression<Func<T, bool>> predicate);
        Task<bool> DeleteRangeAsync(IEnumerable<T> values);
        Task<bool> AddRangeAsync(IEnumerable<T> entities);
    }
}
