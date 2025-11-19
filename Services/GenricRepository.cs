using Microsoft.EntityFrameworkCore;
using PDF_REPORT.Data;
using PDF_REPORT.Interfaces;

namespace PDF_REPORT.Services
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _db;
        private readonly DbSet<T> _set;

        public GenericRepository(ApplicationDbContext db)
        {
            _db = db;
            _set = _db.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();
        public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);
        public async Task<T> AddAsync(T entity)
        {
            _set.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(T entity)
        {
            _set.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity == null) return;
            _set.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task BulkInsertAsync(IEnumerable<T> entities)
        {
            await _set.AddRangeAsync(entities);
            await _db.SaveChangesAsync();
        }
    }
}