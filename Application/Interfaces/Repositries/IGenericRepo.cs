using System.Linq.Expressions;

namespace Application.Interfaces.Repositries
{
    public interface IGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<bool> AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        public bool SaveChanges();
        Task<bool> SaveChangesAsync();
        Task<IQueryable<T>> GetFilterAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IQueryable<T>> include = null
        );
    }
}
