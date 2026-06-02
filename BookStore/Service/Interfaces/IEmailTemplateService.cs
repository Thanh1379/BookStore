namespace BookStore.Service.Interfaces
{
    public interface IEmailTemplateService
    {
        Task<string> GetLoginAlertTemplateAsync(string userName, string ipAddress, string userAgent);
        Task<string> GetForgotPasswordTemplateAsync(string userName, string otp);
        Task<string> GetAdminCreatedUserTemplateAsync(string userName, string password);
    }
}
