using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>OrderItem varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface IOrderItemRepository
    {
        IQueryable<OrderItem> Query();
        List<OrderItem> GetAll();
        Task<List<OrderItem>> GetAllAsync(params Expression<Func<OrderItem, object>>[] includes);
        Task<List<OrderItem>> GetWhereAsync(Expression<Func<OrderItem, bool>> predicate, params Expression<Func<OrderItem, object>>[] includes);
        OrderItem? GetById(int id);
        Task<OrderItem?> GetByIdAsync(int id);
        Task<OrderItem?> FirstOrDefaultAsync(Expression<Func<OrderItem, bool>> predicate, params Expression<Func<OrderItem, object>>[] includes);
        Task AddAsync(OrderItem entity);
        void Update(OrderItem entity);
        void Remove(OrderItem entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<OrderItem, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<OrderItem, bool>> predicate);
        Task SaveAsync();
        // --- Sipariş kalemine özel metotlar ---
        Task<bool> IsProductSoldAsync(int productId);
        Task<int> GetSoldQuantityAsync(int productId);
    }
}
