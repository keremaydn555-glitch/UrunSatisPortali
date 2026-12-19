using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Category varlığına ait bağımsız repository uygulaması (EF Core).</summary>
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<Category> _dbSet;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<Category>();
        }

        public IQueryable<Category> Query() => _dbSet.AsQueryable();

        public List<Category> GetAll() => _dbSet.ToList();

        public async Task<List<Category>> GetAllAsync(params Expression<Func<Category, object>>[] includes)
        {
            IQueryable<Category> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.ToListAsync();
        }

        public async Task<List<Category>> GetWhereAsync(Expression<Func<Category, bool>> predicate, params Expression<Func<Category, object>>[] includes)
        {
            IQueryable<Category> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.Where(predicate).ToListAsync();
        }

        public Category? GetById(int id) => _dbSet.Find(id);

        public async Task<Category?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<Category?> FirstOrDefaultAsync(Expression<Func<Category, bool>> predicate, params Expression<Func<Category, object>>[] includes)
        {
            IQueryable<Category> query = _dbSet;
            foreach (var include in includes) query = query.Include(include);
            return await query.FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(Category entity) => await _dbSet.AddAsync(entity);

        public void Update(Category entity) => _dbSet.Update(entity);

        public void Remove(Category entity) => _dbSet.Remove(entity);

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null) _dbSet.Remove(entity);
        }

        public async Task<int> CountAsync(Expression<Func<Category, bool>>? predicate = null)
            => predicate == null ? await _dbSet.CountAsync() : await _dbSet.CountAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<Category, bool>> predicate) => await _dbSet.AnyAsync(predicate);

        public async Task SaveAsync() => await _context.SaveChangesAsync();
        // --- Kategoriye özel metotlar ---
        public async Task<List<Category>> GetActiveOrderedAsync()
            => await _dbSet.Include(c => c.Products).Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder).ThenBy(c => c.CategoryName).ToListAsync();

        public async Task<bool> NameExistsAsync(string name, int? exceptId = null)
            => await _dbSet.AnyAsync(c => c.CategoryName == name && (exceptId == null || c.Id != exceptId));
    }
}
