using System.Linq.Expressions;

namespace DigiStore.Repository
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();

        IEnumerable<T> Get(Expression<Func<T, bool>> filter);

        T GetById(object id);

        T GetFirstOrDefault(Expression<Func<T, bool>> filter);

        void Add(T entity);

        void Update(T entity);

        void Remove(T entity);

        void RemoveRange(IEnumerable<T> entities);
    }
}