using Microsoft.EntityFrameworkCore;
using MultiTenancy.Data.Entities;

namespace MultiTenancy.Repository.Context
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options)
        {
        }
        public DbSet<Tenant> Tenants { get; set; }


    }

}
