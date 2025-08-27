namespace MultiTenancy.Core.Entities.Master
{
    public class Tenant : BaseEntity
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string ConnectionString { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public string Identifier { get; set; } // Unique identifier for the tenant, e.g., "tenant1"
        public User? User { get; set; }
    }

}
