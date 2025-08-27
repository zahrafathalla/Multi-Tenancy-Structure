using MultiTenancy.Core.Entities;

namespace MultiTenancy.Core.RepositoryContracts
{
    public interface IMasterGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        IQueryable<T> GetAll();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveChangesAsync();
    }
}
