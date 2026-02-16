using LCManagement.Manager.Contracts;
using LCManagement.Repository.Contracts;
using System.Linq.Expressions;

namespace LCManagement.Manager.Base
{
    public abstract class BaseManager<T> : IBaseManager<T> where T : class
    {
        private readonly IBaseRepository<T> _baseRepository;

        public BaseManager(IBaseRepository<T> baseRepository)
        {
            _baseRepository = baseRepository;
        }

        public virtual async Task<ICollection<T>> GetAllAsync()
        {
            return await _baseRepository.GetAllAsync();
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await _baseRepository.GetByIdAsync(id);
        }

        public virtual async Task<T> CreateAsync(T entity)
        {
            return await _baseRepository.CreateAsync(entity);
        }

        public virtual Task<bool> CreateBulkAsync(IEnumerable<T> entities)
        {
            return _baseRepository.CreateBulkAsync(entities);
        }
        public virtual Task<bool> CreateBulkInsertAsync(IEnumerable<T> entities)
        {
            return _baseRepository.CreateBulkInsertAsync(entities);
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            return await _baseRepository.UpdateAsync(entity);
        }

        public virtual Task<bool> UpdateBulkAsync(IEnumerable<T> entities)
        {
            return _baseRepository.UpdateBulkAsync(entities);
        }
        public virtual Task<bool> UpdateBulkInsertAsync(IEnumerable<T> entities)
        {
            return _baseRepository.UpdateBulkInsertAsync(entities);
        }

        public virtual async Task<bool> DeleteAsync(T entity)
        {
            return await _baseRepository.DeleteAsync(entity);
        }

        public virtual Task<bool> DeleteBulkAsync(IEnumerable<T> entities)
        {
            return _baseRepository.DeleteBulkAsync(entities);
        }

        public virtual Task CreateWithoutSaveAsync(T entity)
        {
            return _baseRepository.CreateWithoutSaveAsync(entity);
        }

        public virtual Task CreateBulkWithoutSaveAsync(IEnumerable<T> entities)
        {
            return _baseRepository.CreateBulkWithoutSaveAsync(entities);
        }

        public virtual Task UpdateWithoutSaveAsync(T entity)
        {
            return _baseRepository.UpdateWithoutSaveAsync(entity);
        }

        public virtual Task UpdateBulkWithoutSaveAsync(IEnumerable<T> entities)
        {
            return _baseRepository.UpdateBulkWithoutSaveAsync(entities);
        }

        public virtual Task DeleteWithoutSaveAsync(T entity)
        {
            return _baseRepository.DeleteWithoutSaveAsync(entity);
        }

        public virtual async Task<(ICollection<T> Data, int TotalRecords)> GetPaginatedAsync(
            int page, 
            int pageSize, 
            string searchTerm = null, 
            string sortField = null, 
            string sortOrder = "asc",
            Expression<Func<T, bool>> additionalFilter = null,
            ICollection<Shared.Pagination.AdditionalFilter> additionalFilters = null)
        {
            return await _baseRepository.GetPaginatedAsync(page, pageSize, searchTerm, sortField, sortOrder, additionalFilter,additionalFilters);
        }
    }
}
