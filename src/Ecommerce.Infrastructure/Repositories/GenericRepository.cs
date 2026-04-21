using Ecommerce.Domain.Interfaces.Repositories;
using Ecommerce.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Ecommerce.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected EcommerceDbContext _context;
        internal DbSet<T> dbSet;
        public GenericRepository(EcommerceDbContext context)
        {
            _context = context;
            dbSet = context.Set<T>();
        }


        #region Methods

        public virtual async Task<T> Add(T entity)
        {
            await dbSet.AddAsync(entity);
            return entity;
        }

        public DbSet<T> All()
        {
            return dbSet;
        }

        public virtual Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<T>> Find(Expression<Func<T, bool>> predicate)
        {
            return await dbSet.Where(predicate).ToListAsync();
        }

        public async Task<T> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await dbSet.FirstOrDefaultAsync(predicate);
        }

        public async Task<T> GetById(int id)
        {
            return await dbSet.FindAsync(id);
        }

        public virtual Task<bool> DeleteRangeAsync(IEnumerable<T> values)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<T> Update(T entity)
        {
            dbSet.Update(entity);
            await Task.CompletedTask;
            return entity;
        }

        public virtual Task<bool> Upsert(T entity)
        {
            throw new NotImplementedException();
        }

        public virtual async Task<bool> AddRangeAsync(IEnumerable<T> entities)
        {
            if (entities == null || !entities.Any())
                return false;

            await dbSet.AddRangeAsync(entities);
            return true;
        }

        #endregion
    }
}
