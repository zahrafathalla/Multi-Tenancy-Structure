
namespace MultiTenancy.Core.Entities.Master
{
    public class Role : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<RoleAction> RoleActions { get; set; } = new List<RoleAction>();


    }
}
