namespace BookStore.Service.Interfaces
{
    public interface IResetPasswordTokenService
    {
        string CreateResetPasswordToken(string email);
        Task<bool> ValidateResetPasswordTokenAsync(string email, string token);
    }
}
