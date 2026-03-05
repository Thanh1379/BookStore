namespace BookStore.Service.Interfaces
{
    public interface IOtpService
    {
        string CreateOtp(string email);
        Task<bool> ValidateOtp(string email, string otp);
    }
}
