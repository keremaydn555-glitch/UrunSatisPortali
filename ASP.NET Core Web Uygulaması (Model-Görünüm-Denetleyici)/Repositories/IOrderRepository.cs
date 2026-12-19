using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Order varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface IOrderRepository
    {
        IQueryable<Order> Query();
        List<Order> GetAll();
        Task<List<Order>> GetAllAsync(params Expression<Func<Order, object>>[] includes);
        Task<List<Order>> GetWhereAsync(Expression<Func<Order, bool>> predicate, params Expression<Func<Order, object>>[] includes);
        Order? GetById(int id);
        Task<Order?> GetByIdAsync(int id);
        Task<Order?> FirstOrDefaultAsync(Expression<Func<Order, bool>> predicate, params Expression<Func<Order, object>>[] includes);
        Task AddAsync(Order entity);
        void Update(Order entity);
        void Remove(Order entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<Order, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<Order, bool>> predicate);
        Task SaveAsync();
        // --- Siparişe özel metotlar ---
        Task<Order?> GetWithItemsAsync(int id);
        Task<List<Order>> GetByUserAsync(string userId, string? email = null);
        Task<List<Order>> GetByStatusAsync(string? status);
    }
}
