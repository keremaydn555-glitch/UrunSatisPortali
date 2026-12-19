using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>ProductReview varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface IProductReviewRepository
    {
        IQueryable<ProductReview> Query();
        List<ProductReview> GetAll();
        Task<List<ProductReview>> GetAllAsync(params Expression<Func<ProductReview, object>>[] includes);
        Task<List<ProductReview>> GetWhereAsync(Expression<Func<ProductReview, bool>> predicate, params Expression<Func<ProductReview, object>>[] includes);
        ProductReview? GetById(int id);
        Task<ProductReview?> GetByIdAsync(int id);
        Task<ProductReview?> FirstOrDefaultAsync(Expression<Func<ProductReview, bool>> predicate, params Expression<Func<ProductReview, object>>[] includes);
        Task AddAsync(ProductReview entity);
        void Update(ProductReview entity);
        void Remove(ProductReview entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<ProductReview, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<ProductReview, bool>> predicate);
        Task SaveAsync();
        // --- Yoruma özel metotlar ---
        Task<List<ProductReview>> GetApprovedByProductAsync(int productId);
        Task<List<ProductReview>> GetRecentAsync(int take);
    }
}
