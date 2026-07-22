using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace DigiStore.Repository
{
    public interface IGenericRepository<TEntity>
        where TEntity : class
    {
        IQueryable<TEntity> GetQuery();

        IEnumerable<TEntity> GetAll();

        Task<List<TEntity>> GetAllAsync();

        TEntity? GetById(object id);

        Task<TEntity?> GetByIdAsync(object id);

        IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate);

        bool Any(Expression<Func<TEntity, bool>> predicate);

        int Count();

        void Add(TEntity entity);

        Task AddAsync(TEntity entity);

        void AddRange(IEnumerable<TEntity> entities);

        Task AddRangeAsync(IEnumerable<TEntity> entities);

        void Update(TEntity entity);

        void Delete(TEntity entity);

        void Delete(object id);

        void Save();

        Task<int> SaveAsync();
    }
}