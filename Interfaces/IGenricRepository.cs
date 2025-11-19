using PDF_REPORT.DTOs;

namespace PDF_REPORT.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task BulkInsertAsync(IEnumerable<T> entities);
        
    }
}
