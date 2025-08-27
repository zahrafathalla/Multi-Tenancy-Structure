using Microsoft.EntityFrameworkCore;
using MultiTenancy.Core.Entities;
using MultiTenancy.Core.RepositoryContracts;
using MultiTenancy.Repository.Context;

namespace MultiTenancy.Repository.TenantRepositories
{
    public class TenantRepository<T> : ITenantRepository<T> where T : class, BaseEntity
    {
        private readonly TenantDbContext _dbContext;
        private readonly DbSet<T> _dbSet;

        public TenantRepository(TenantDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public IQueryable<T> GetAll() => _dbSet.AsQueryable();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Delete(T entity) => _dbSet.Remove(entity);

        public async Task SaveChangesAsync() => await _dbContext.SaveChangesAsync();
    }
}
