using System.Linq.Expressions;

namespace ElectroParts.Data.Repository.Contracts.Common
{
    public interface IRepository<TEntity>
        where TEntity : class
    {
        IQueryable<TEntity> GetAll();
        IQueryable<TEntity> GetAllAsNoTracking();
        void Add(TEntity entity);
        Task AddAsync(TEntity entity);

        void AddRange(IEnumerable<TEntity> entityCollection);
        Task AddRangeAsync(IEnumerable<TEntity> entityCollection);


        void Update(TEntity entity);
        

        void UpdateRange(IEnumerable<TEntity> entityCollection);
        

        void Remove(TEntity entity);
        

        void RemoveRange(IEnumerable<TEntity> entityCollection);
        

        int SaveChanges();
        Task<int> SaveChangesAsync();

        Task<int> CountAsync();//Returns the total number of entities in the repository asynchronously.
        Task<TEntity?> GetByIdAsync(int id);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
