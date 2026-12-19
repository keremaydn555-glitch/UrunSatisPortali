using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>OrderItem varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<OrderItem> _dbSet;

        public OrderItemRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<OrderItem>();
        }

        public IQueryable<OrderItem> Query() => _dbSet.AsQueryable();

        public List<OrderItem> GetAll() => _dbSet.ToList();

        public async Task<List<OrderItem>> GetAllAsync(params Expression<Func<OrderItem, object>>[] includes)
        {
            IQueryable<OrderItem> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<OrderItem>> GetWhereAsync(Expression<Func<OrderItem, bool>> predicate, params Expression<Func<OrderItem, object>>[] includes)
        {
            IQueryable<OrderItem> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public OrderItem? GetById(int id) => _dbSet.Find(id);

        public async Task<OrderItem?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<OrderItem?> FirstOrDefaultAsync(Expression<Func<OrderItem, bool>> predicate, params Expression<Func<OrderItem, object>>[] includes)
        {
            IQueryable<OrderItem> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(OrderItem entity) => await _dbSet.AddAsync(entity);

        public void Update(OrderItem entity) => _dbSet.Update(entity);

        public void Remove(OrderItem entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<OrderItem, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<OrderItem, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Sipariş kalemine özel metotlar ---
        public async Task<bool> IsProductSoldAsync(int productId)
            => await _dbSet.AnyAsync(oi => oi.ProductId == productId);

        public async Task<int> GetSoldQuantityAsync(int productId)
            => await _dbSet.Where(oi => oi.ProductId == productId).SumAsync(oi => oi.Quantity);
    }
}
