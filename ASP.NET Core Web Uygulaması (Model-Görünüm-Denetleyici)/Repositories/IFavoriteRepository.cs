using System.Linq.Expressions;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Repositories
{
    /// <summary>Favorite varlığına ait bağımsız repository sözleşmesi (generic değildir).</summary>
    public interface IFavoriteRepository
    {
        IQueryable<Favorite> Query();
        List<Favorite> GetAll();
        Task<List<Favorite>> GetAllAsync(params Expression<Func<Favorite, object>>[] includes);
        Task<List<Favorite>> GetWhereAsync(Expression<Func<Favorite, bool>> predicate, params Expression<Func<Favorite, object>>[] includes);
        Favorite? GetById(int id);
        Task<Favorite?> GetByIdAsync(int id);
        Task<Favorite?> FirstOrDefaultAsync(Expression<Func<Favorite, bool>> predicate, params Expression<Func<Favorite, object>>[] includes);
        Task AddAsync(Favorite entity);
        void Update(Favorite entity);
        void Remove(Favorite entity);
        Task DeleteAsync(int id);
        Task<int> CountAsync(Expression<Func<Favorite, bool>>? predicate = null);
        Task<bool> AnyAsync(Expression<Func<Favorite, bool>> predicate);
        Task SaveAsync();
        // --- Favoriye özel metotlar ---
        Task<bool> IsFavoriteAsync(string userId, int productId);
        Task<HashSet<int>> GetProductIdsByUserAsync(string userId);
    }
}
