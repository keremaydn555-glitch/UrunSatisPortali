using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Product varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Product> _dbSet;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Product>();
        }

        public IQueryable<Product> Query() => _dbSet.AsQueryable();

        public List<Product> GetAll() => _dbSet.ToList();

        public async Task<List<Product>> GetAllAsync(params Expression<Func<Product, object>>[] includes)
        {
            IQueryable<Product> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<Product>> GetWhereAsync(Expression<Func<Product, bool>> predicate, params Expression<Func<Product, object>>[] includes)
        {
            IQueryable<Product> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public Product? GetById(int id) => _dbSet.Find(id);

        public async Task<Product?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<Product?> FirstOrDefaultAsync(Expression<Func<Product, bool>> predicate, params Expression<Func<Product, object>>[] includes)
        {
            IQueryable<Product> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(Product entity) => await _dbSet.AddAsync(entity);

        public void Update(Product entity) => _dbSet.Update(entity);

        public void Remove(Product entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<Product, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<Product, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Ürüne özel metotlar ---
        public async Task<List<Product>> GetActiveWithCategoryAsync()
            => await _dbSet.Include(p => p.Category).Include(p => p.Reviews)
                .Where(p => p.IsActive && p.Category != null && p.Category.IsActive)
                .OrderByDescending(p => p.Id).ToListAsync();

        public async Task<List<Product>> GetFeaturedAsync(int take)
            => await _dbSet.Include(p => p.Category).Include(p => p.Reviews)
                .Where(p => p.IsActive && p.IsFeatured)
                .OrderByDescending(p => p.Id).Take(take).ToListAsync();

        public async Task<List<Product>> GetLowStockAsync(int threshold = 5)
            => await _dbSet.Include(p => p.Category)
                .Where(p => p.Stock <= threshold).OrderBy(p => p.Stock).ToListAsync();
    }
}
