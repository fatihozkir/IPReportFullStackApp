namespace SharedKernel.Application.Managers.Abstracts
{
    /// <summary>
    /// The contract which defines the generic application level operations for querying and managing an entity type
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public interface IManagerBase<TEntity, TKey> where TEntity : class where TKey : notnull
    {
        IQueryable<TEntity> GetQuery();
        Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken);
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken);
        Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken);
        Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken);
        Task DeleteAsync(TKey id, CancellationToken cancellationToken);

    }
}
