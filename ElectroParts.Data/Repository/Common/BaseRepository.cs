namespace ElectroParts.Data.Repository.Common
{
    using ElectroParts.Data.Context;
    using ElectroParts.Data.Repository.Contracts.Common;
    using Microsoft.EntityFrameworkCore;
    using System.Linq.Expressions;

    public abstract class BaseRepository<TEntity> : IRepository<TEntity>, IDisposable
        where TEntity : class
    {
        protected ElectroPartsDbContext DbContext { get; }
        protected DbSet<TEntity> DbSet { get; }

        protected BaseRepository(ElectroPartsDbContext dbContext)
        {
            this.DbContext = dbContext;
            this.DbSet = dbContext.Set<TEntity>();
        }

        public void Dispose()
        {
            this.DbContext?.Dispose();
        }

        //->IRepository<TEntity> implementation->

        public IQueryable<TEntity> GetAll()
        {
            return this.DbSet.AsQueryable();
        }

        public IQueryable<TEntity> GetAllAsNoTracking()
        {  
            return this.DbSet.AsNoTracking().AsQueryable();
        }


        public void Add(TEntity entity)
        {
            DbSet.Add(entity);
        }

        public async Task AddAsync(TEntity entity)
        {
            await DbSet.AddAsync(entity);
        }

        public void AddRange(IEnumerable<TEntity> entityCollection)
        {
            DbSet.AddRange(entityCollection);
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entityCollection)
        {
            await DbSet.AddRangeAsync(entityCollection);
        }

        public void Update(TEntity entity)
        {
            DbSet.Update(entity);
        }

        

        public void Remove(TEntity entity)
        {
            DbSet.Remove(entity);
        }
               

        public void RemoveRange(IEnumerable<TEntity> entityCollection)
        {
            DbSet.RemoveRange(entityCollection);
        }
               

        public int SaveChanges()
        {
            return DbContext.SaveChanges();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await DbContext.SaveChangesAsync();
        }

        public void UpdateRange(IEnumerable<TEntity> entityCollection)
        {
            DbSet.UpdateRange(entityCollection);
        }

        //NEW Ads
        public async Task<int> CountAsync()
        {
            return await this.DbSet.CountAsync();
        }
        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await this.DbSet.FindAsync(id);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await this.DbSet.AnyAsync(predicate);
        }
    }
}
