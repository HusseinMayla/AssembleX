using AssembleX.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssembleX.Infrastructure.Repositories
{
    public class Repository<T, TContext> : IRepository<T, TContext>
        where T : class
        where TContext : DbContext
    {
        protected readonly TContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(TContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<List<T>> GetAllAsListAsync(bool asNoTracking = false)
        {
            return asNoTracking
                ? await _dbSet.AsNoTracking().ToListAsync()
                : await _dbSet.ToListAsync();
        }

        public IQueryable<T> GetAll(bool asNoTracking = false)
        {
            return asNoTracking ? _dbSet.AsNoTracking() : _dbSet.AsQueryable();
        }

        public async Task<T?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T> InsertAsync(T entity, bool saveImmediately = false)
        {
            await _dbSet.AddAsync(entity);
            if (saveImmediately)
            {
                await _context.SaveChangesAsync();
            }
            return entity;
        }

        public async Task UpdateAsync(T entity, bool saveImmediately = false)
        {
            _dbSet.Update(entity);
            if (saveImmediately)
            {
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(object id, bool saveImmediately = false)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                await DeleteAsync(entity, saveImmediately);
            }
        }

        public async Task DeleteAsync(T entity, bool saveImmediately = false)
        {
            _dbSet.Remove(entity);
            if (saveImmediately)
            {
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
