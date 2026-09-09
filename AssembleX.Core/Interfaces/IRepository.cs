using Microsoft.EntityFrameworkCore;

namespace AssembleX.Core.Interfaces
{
    public interface IRepository<T, TContext> where T : class where TContext : DbContext
    {
        Task<List<T>> GetAllAsListAsync(bool asNoTracking = false);
        IQueryable<T> GetAll(bool asNoTracking = false);
        Task<T?> GetByIdAsync(object id);
        Task<T> InsertAsync(T entity, bool saveImmediately = false);
        Task UpdateAsync(T entity, bool saveImmediately = false);
        Task DeleteAsync(object id, bool saveImmediately = false);
        Task DeleteAsync(T entity, bool saveImmediately = false);
        Task<int> SaveChangesAsync();
    }
}
