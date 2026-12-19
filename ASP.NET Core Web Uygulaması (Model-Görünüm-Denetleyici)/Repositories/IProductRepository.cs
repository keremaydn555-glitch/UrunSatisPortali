using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Product varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface IProductRepository
    {
        IQueryable<Product> Query();
        List<Product> GetAll();
        Task<List<Product>> GetAllAsync(params Expression<Func<Product, object>>[] includes);
        Task<List<Product>> GetWhereAsync(Expression<Func<Product, bool>> predicate, params Expression<Func<Product, object>>[] includes);
        Product? GetById(int id);
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> FirstOrDefaultAsync(Expression<Func<Product, bool>> predicate, params Expression<Func<Product, object>>[] includes);
        Task AddAsync(Product entity);
        void Update(Product entity);
        void Remove(Product entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<Product, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<Product, bool>> predicate);
        Task SaveAsync();
        // --- Ürüne özel metotlar ---
        Task<List<Product>> GetActiveWithCategoryAsync();
        Task<List<Product>> GetFeaturedAsync(int take);
        Task<List<Product>> GetLowStockAsync(int threshold = 5);
    }
}
