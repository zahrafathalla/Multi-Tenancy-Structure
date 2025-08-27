namespace MultiTenancy.Services.Dtos.AccountDtos
{
    public class AuthModel
    {
        public required string UserId { get; set; }
        public required string Email { get; set; }

        public int TenantId { get; set; }
        public string TenantIdentifier { get; set; }

        public required string UserName { get; set; }
        public IEnumerable<string>? Roles { get; set; }
        public string? AccessToken { get; set; }
        public DateTime? AccessTokenExpiresAt { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
        public bool IsEmailConfirmed { get; set; }

    }
}
