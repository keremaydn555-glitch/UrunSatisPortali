using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Coupon varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class CouponRepository : ICouponRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Coupon> _dbSet;

        public CouponRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Coupon>();
        }

        public IQueryable<Coupon> Query() => _dbSet.AsQueryable();

        public List<Coupon> GetAll() => _dbSet.ToList();

        public async Task<List<Coupon>> GetAllAsync(params Expression<Func<Coupon, object>>[] includes)
        {
            IQueryable<Coupon> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<Coupon>> GetWhereAsync(Expression<Func<Coupon, bool>> predicate, params Expression<Func<Coupon, object>>[] includes)
        {
            IQueryable<Coupon> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public Coupon? GetById(int id) => _dbSet.Find(id);

        public async Task<Coupon?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<Coupon?> FirstOrDefaultAsync(Expression<Func<Coupon, bool>> predicate, params Expression<Func<Coupon, object>>[] includes)
        {
            IQueryable<Coupon> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(Coupon entity) => await _dbSet.AddAsync(entity);

        public void Update(Coupon entity) => _dbSet.Update(entity);

        public void Remove(Coupon entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<Coupon, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<Coupon, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Kupona özel metotlar ---
        public async Task<Coupon?> GetValidByCodeAsync(string code)
        {
            var normalized = code.Trim().ToUpper();
            return await _dbSet.FirstOrDefaultAsync(c => c.Code.ToUpper() == normalized && c.IsActive && c.ExpiryDate >= DateTime.Now);
        }

        public async Task<List<Coupon>> GetActiveAsync()
            => await _dbSet.Where(c => c.IsActive && c.ExpiryDate >= DateTime.Now)
                .OrderByDescending(c => c.DiscountPercent).ToListAsync();
    }
}
