using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Category varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface ICategoryRepository
    {
        IQueryable<Category> Query();
        List<Category> GetAll();
        Task<List<Category>> GetAllAsync(params Expression<Func<Category, object>>[] includes);
        Task<List<Category>> GetWhereAsync(Expression<Func<Category, bool>> predicate, params Expression<Func<Category, object>>[] includes);
        Category? GetById(int id);
        Task<Category?> GetByIdAsync(int id);
        Task<Category?> FirstOrDefaultAsync(Expression<Func<Category, bool>> predicate, params Expression<Func<Category, object>>[] includes);
        Task AddAsync(Category entity);
        void Update(Category entity);
        void Remove(Category entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<Category, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<Category, bool>> predicate);
        Task SaveAsync();
        // --- Kategoriye özel metotlar ---
        Task<List<Category>> GetActiveOrderedAsync();
        Task<bool> NameExistsAsync(string name, int? exceptId = null);
    }
}
