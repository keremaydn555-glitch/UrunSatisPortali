using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Favorite varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Favorite> _dbSet;

        public FavoriteRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Favorite>();
        }

        public IQueryable<Favorite> Query() => _dbSet.AsQueryable();

        public List<Favorite> GetAll() => _dbSet.ToList();

        public async Task<List<Favorite>> GetAllAsync(params Expression<Func<Favorite, object>>[] includes)
        {
            IQueryable<Favorite> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<Favorite>> GetWhereAsync(Expression<Func<Favorite, bool>> predicate, params Expression<Func<Favorite, object>>[] includes)
        {
            IQueryable<Favorite> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public Favorite? GetById(int id) => _dbSet.Find(id);

        public async Task<Favorite?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<Favorite?> FirstOrDefaultAsync(Expression<Func<Favorite, bool>> predicate, params Expression<Func<Favorite, object>>[] includes)
        {
            IQueryable<Favorite> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(Favorite entity) => await _dbSet.AddAsync(entity);

        public void Update(Favorite entity) => _dbSet.Update(entity);

        public void Remove(Favorite entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<Favorite, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<Favorite, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Favoriye özel metotlar ---
        public async Task<bool> IsFavoriteAsync(string userId, int productId)
            => await _dbSet.AnyAsync(f => f.AppUserId == userId && f.ProductId == productId);

        public async Task<HashSet<int>> GetProductIdsByUserAsync(string userId)
            => (await _dbSet.Where(f => f.AppUserId == userId).Select(f => f.ProductId).ToListAsync()).ToHashSet();
    }
}
