namespace MultiTenancy.Data.Entities
{
    public class Tenant
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string ConnectionString { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}
