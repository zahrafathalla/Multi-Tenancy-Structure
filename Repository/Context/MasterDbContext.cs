using Microsoft.EntityFrameworkCore;
using MultiTenancy.Core.Entities.Master;

namespace MultiTenancy.Repository.Context
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options)
        {
        }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<MultiTenancy.Core.Entities.Master.Action> Actions { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<RoleAction> RoleActions { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }





    }

}
