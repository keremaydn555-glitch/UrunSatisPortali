using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Order varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Order> _dbSet;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Order>();
        }

        public IQueryable<Order> Query() => _dbSet.AsQueryable();

        public List<Order> GetAll() => _dbSet.ToList();

        public async Task<List<Order>> GetAllAsync(params Expression<Func<Order, object>>[] includes)
        {
            IQueryable<Order> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<Order>> GetWhereAsync(Expression<Func<Order, bool>> predicate, params Expression<Func<Order, object>>[] includes)
        {
            IQueryable<Order> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public Order? GetById(int id) => _dbSet.Find(id);

        public async Task<Order?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<Order?> FirstOrDefaultAsync(Expression<Func<Order, bool>> predicate, params Expression<Func<Order, object>>[] includes)
        {
            IQueryable<Order> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(Order entity) => await _dbSet.AddAsync(entity);

        public void Update(Order entity) => _dbSet.Update(entity);

        public void Remove(Order entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<Order, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<Order, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Siparişe özel metotlar ---
        public async Task<Order?> GetWithItemsAsync(int id)
            => await _dbSet.Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<List<Order>> GetByUserAsync(string userId, string? email = null)
            => await _dbSet.Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Where(o => o.AppUserId == userId || (email != null && o.CustomerEmail == email))
                .OrderByDescending(o => o.OrderDate).ToListAsync();

        public async Task<List<Order>> GetByStatusAsync(string? status)
        {
            var query = _dbSet.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(o => o.Status == status);
            return await query.OrderByDescending(o => o.OrderDate).ToListAsync();
        }
    }
}
