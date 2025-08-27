namespace MultiTenancy.Core.Entities.Master
{
    public class Action : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }   // e.g. "CreateUser", "DeleteOrder", "ViewReports"
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<RoleAction> RoleActions { get; set; } = new List<RoleAction>();
    }

}
