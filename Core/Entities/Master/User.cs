namespace MultiTenancy.Core.Entities.Master
{
    public class User : BaseEntity
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsEmailVerified { get; set; } = false;
        public string? PhoneNumber { get; set; }
        public string? VerificationOTP { get; set; }
        public DateTime? VerificationOTPExpiration { get; set; }
        public string? PasswordResetOTP { get; set; }
        public DateTime? PasswordResetOTPExpiration { get; set; }
        public ICollection<RefreshToken>? RefreshTokens { get; set; } = new List<RefreshToken>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public int RoleId { get; set; }
        public Role Role { get; set; }
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }
        public DateTime? LastLogoutAt { get; set; }
    }
}
