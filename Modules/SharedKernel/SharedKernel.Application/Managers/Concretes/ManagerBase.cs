using SharedKernel.Application.Managers.Abstracts;
using SharedKernel.Core.Base;
using SharedKernel.Core.Repositories.Abstracts;

namespace SharedKernel.Application.Managers.Concretes
{
    /// <summary>
    /// The abstract class which implements the generic application level operations for querying and managing an entity type
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class ManagerBase<TEntity, TKey> : IManagerBase<TEntity, TKey> where TEntity : EntityBase<TKey> where TKey : notnull
    {
        protected readonly IRepositoryBase<TEntity, TKey> _repositoryBase;

        protected ManagerBase(IRepositoryBase<TEntity, TKey> repositoryBase)
        {
            _repositoryBase = repositoryBase ?? throw new ArgumentNullException(nameof(repositoryBase));
        }

        public virtual IQueryable<TEntity> GetQuery()
        {
            return _repositoryBase.GetQuery();
        }

        public virtual Task<List<TEntity>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _repositoryBase.GetAllAsync(cancellationToken);
        }

        public virtual Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken)
        {
            return _repositoryBase.GetByIdAsync(id, cancellationToken);
        }

        public virtual async Task<TEntity> InsertAsync(TEntity entity, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(entity);
            var result = await _repositoryBase.InsertAsync(entity, cancellationToken);
            await _repositoryBase.SaveChangesAsync(cancellationToken);
            return result;
        }

        public virtual async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(entity);
            var updatedResult = _repositoryBase.Update(entity);
            await _repositoryBase.SaveChangesAsync(cancellationToken);
            return updatedResult;
        }

        public virtual async Task DeleteAsync(TKey id, CancellationToken cancellationToken)
        {
            await _repositoryBase.DeleteAsync(id, cancellationToken);
            await _repositoryBase.SaveChangesAsync(cancellationToken);
        }

    }
}
