using Microsoft.EntityFrameworkCore;
using SharedKernel.Core.Base;
using SharedKernel.Core.Repositories.Abstracts;

namespace SharedKernel.EntityFramework.Repositories.Concretes
{
    /// <summary>
    /// The abstract class which implements the generic Entity Framework repository operations for an entity type
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TDbContext"></typeparam>
    public abstract class RepositoryBase<TEntity, TKey, TDbContext> : IRepositoryBase<TEntity, TKey> where TEntity : EntityBase<TKey> where TDbContext : DbContext where TKey : notnull
    {
        private readonly TDbContext _dbContext;
        private readonly DbSet<TEntity> _dbSet;

        protected RepositoryBase(TDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _dbSet = _dbContext.Set<TEntity>();
        }

        /// <summary>
        /// Gets the query of the entity type from the Entity Framework DbSet.
        /// </summary>
        /// <returns></returns>
        public IQueryable<TEntity> GetQuery()
        {
            return _dbSet.AsQueryable();
        }

        /// <summary>
        /// Gets all entities from the Entity Framework DbSet.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Gets an entity by the provided primary key.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken)
        {
            return await _dbSet.FindAsync([id],cancellationToken);
        }

        /// <summary>
        /// Inserts the provided entity into the Entity Framework DbSet.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(entity);

            await _dbSet.AddAsync(entity, cancellationToken);
            return entity;
        }

        /// <summary>
        /// Updates the provided entity in the Entity Framework DbSet.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public TEntity Update(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            return _dbSet.Update(entity).Entity;
        }

        /// <summary>
        /// Deletes an entity by the provided primary key.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NullReferenceException"></exception>
        public async Task DeleteAsync(TKey id, CancellationToken cancellationToken)
        {
            var entity = await _dbSet.FindAsync([id],cancellationToken);
            if (entity == null) throw new NullReferenceException(nameof(entity));

            _dbSet.Remove(entity);
        }

        /// <summary>
        /// Saves the tracked database changes through the Entity Framework DbContext.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
