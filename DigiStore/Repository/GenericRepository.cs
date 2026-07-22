using DigiStore.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DigiStore.Repository
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
        where TEntity : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<TEntity> _db;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _db = context.Set<TEntity>();
        }

        public IEnumerable<TEntity> GetAll()
        {
            return _db.ToList();
        }

        public TEntity? GetById(object id)
        {
            return _db.Find(id);
        }

        public IEnumerable<TEntity> Find(Expression<Func<TEntity, bool>> predicate)
        {
            return _db.Where(predicate).ToList();
        }

        public void Add(TEntity entity)
        {
            _db.Add(entity);
        }

        public void AddRange(IEnumerable<TEntity> entities)
        {
            _db.AddRange(entities);
        }

        public void Update(TEntity entity)
        {
            _db.Update(entity);
        }

        public void Delete(TEntity entity)
        {
            _db.Remove(entity);
        }

        public void Delete(object id)
        {
            var entity = _db.Find(id);

            if (entity != null)
                _db.Remove(entity);
        }

        public int Count()
        {
            return _db.Count();
        }

        public bool Any(Expression<Func<TEntity, bool>> predicate)
        {
            return _db.Any(predicate);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
        public IQueryable<TEntity> GetQuery()
        {
            return _db.AsQueryable();
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            return await _db.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(object id)
        {
            return await _db.FindAsync(id);
        }

        public async Task AddAsync(TEntity entity)
        {
            await _db.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            await _db.AddRangeAsync(entities);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}