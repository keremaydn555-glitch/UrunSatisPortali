using System.Linq.Expressions;

namespace UrunSatisPortali.Repositories
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll();
        List<T> GetAll(params Expression<Func<T, object>>[] includes);
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void Save();
    }
}