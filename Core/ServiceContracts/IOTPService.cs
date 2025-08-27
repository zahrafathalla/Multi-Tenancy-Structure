namespace MultiTenancy.Core.ServiceContacts
{
    public interface IOTPService
    {
        bool VerifyOTP(string email, string otp, string purpose);
        Task<bool> SendOTPToResetPassword(string email);
        Task<bool> SendOTPToSuperAdmin(string email);
        Task<bool> SendOTPToRegister(string email);
        bool VerifyResetPasswordOTP(string email, string otp, string purpose);
        Task<bool> SendOTPIfTwoFactorEnabledAsync(string? email);
    }
}
