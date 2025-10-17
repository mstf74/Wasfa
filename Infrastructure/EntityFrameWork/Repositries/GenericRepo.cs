using Application.Interfaces.Repositries;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.EntityFrameWork.Repositries
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbset;
        public GenericRepo(AppDbContext context)
        {
            _context = context;
            _dbset = context.Set<T>();
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbset.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbset.FindAsync(id);
        }

        public async Task<bool> AddAsync(T entity)
        {
            await _context.AddAsync(entity);
            var result = await SaveChangesAsync();
            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbset.FindAsync(id);
            _context.Remove(entity);
            var result = await SaveChangesAsync();
            return result;
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Detached)
                _context.Update(entry);
            else
                entry.State = EntityState.Modified;
            var result = await SaveChangesAsync();
            return result;
        }

        public async Task<IQueryable<T>> GetFilterAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IQueryable<T>> include = null
        )
        {
            IQueryable<T> query = _dbset;
            if (filter is not null)
                query = query.Where(filter);
            if (include is not null)
                query = include(query);
            return query;
        }

        public bool SaveChanges()
        {
            int result = _context.SaveChanges();
            return result > 0;
        }

        public async Task<bool> SaveChangesAsync()
        {
            int result = await _context.SaveChangesAsync();
            return result > 0;
        }
    }
}
