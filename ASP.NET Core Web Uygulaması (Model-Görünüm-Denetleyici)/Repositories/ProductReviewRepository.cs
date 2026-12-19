using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>ProductReview varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class ProductReviewRepository : IProductReviewRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<ProductReview> _dbSet;

        public ProductReviewRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<ProductReview>();
        }

        public IQueryable<ProductReview> Query() => _dbSet.AsQueryable();

        public List<ProductReview> GetAll() => _dbSet.ToList();

        public async Task<List<ProductReview>> GetAllAsync(params Expression<Func<ProductReview, object>>[] includes)
        {
            IQueryable<ProductReview> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<ProductReview>> GetWhereAsync(Expression<Func<ProductReview, bool>> predicate, params Expression<Func<ProductReview, object>>[] includes)
        {
            IQueryable<ProductReview> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public ProductReview? GetById(int id) => _dbSet.Find(id);

        public async Task<ProductReview?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<ProductReview?> FirstOrDefaultAsync(Expression<Func<ProductReview, bool>> predicate, params Expression<Func<ProductReview, object>>[] includes)
        {
            IQueryable<ProductReview> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(ProductReview entity) => await _dbSet.AddAsync(entity);

        public void Update(ProductReview entity) => _dbSet.Update(entity);

        public void Remove(ProductReview entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<ProductReview, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<ProductReview, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Yoruma özel metotlar ---
        public async Task<List<ProductReview>> GetApprovedByProductAsync(int productId)
            => await _dbSet.Where(r => r.ProductId == productId && r.IsApproved)
                .OrderByDescending(r => r.CreatedDate).ToListAsync();

        public async Task<List<ProductReview>> GetRecentAsync(int take)
            => await _dbSet.Include(r => r.Product)
                .OrderByDescending(r => r.CreatedDate).Take(take).ToListAsync();
    }
}
