using SharedKernel.Core.Base;

namespace SharedKernel.Core.Repositories.Abstracts
{
    /// <summary>
    /// The contract which defines the generic repository operations for an entity type
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public interface IRepositoryBase<TEntity, TKey> where TEntity : EntityBase<TKey> where TKey : notnull
    {
        /// <summary>
        /// Contract for getting the query of the entity type.
        /// </summary>
        /// <returns></returns>
        IQueryable<TEntity> GetQuery();

        /// <summary>
        /// Contract for getting all entities.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Contract for getting an entity by the provided primary key.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for deleting an entity by the provided primary key.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task DeleteAsync(TKey id, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for inserting the provided entity.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for updating the provided entity.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        TEntity Update(TEntity entity);

        /// <summary>
        /// Contract for saving the tracked database changes.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
