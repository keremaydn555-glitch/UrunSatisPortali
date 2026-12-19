using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Coupon varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface ICouponRepository
    {
        IQueryable<Coupon> Query();
        List<Coupon> GetAll();
        Task<List<Coupon>> GetAllAsync(params Expression<Func<Coupon, object>>[] includes);
        Task<List<Coupon>> GetWhereAsync(Expression<Func<Coupon, bool>> predicate, params Expression<Func<Coupon, object>>[] includes);
        Coupon? GetById(int id);
        Task<Coupon?> GetByIdAsync(int id);
        Task<Coupon?> FirstOrDefaultAsync(Expression<Func<Coupon, bool>> predicate, params Expression<Func<Coupon, object>>[] includes);
        Task AddAsync(Coupon entity);
        void Update(Coupon entity);
        void Remove(Coupon entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<Coupon, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<Coupon, bool>> predicate);
        Task SaveAsync();
        // --- Kupona özel metotlar ---
        Task<Coupon?> GetValidByCodeAsync(string code);
        Task<List<Coupon>> GetActiveAsync();
    }
}
