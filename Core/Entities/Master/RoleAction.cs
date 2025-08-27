namespace MultiTenancy.Core.Entities.Master
{
    public class RoleAction : BaseEntity
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public int ActionId { get; set; }
        public Action Action { get; set; }
        public bool IsAllowed { get; set; } = true; //  allow/deny
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }   // Each tenant defines its own actions
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

}
