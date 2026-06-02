using BookStore.Models.Entities;
using BookStore.Service.Interfaces;

namespace BookStore.Service.Implementations
{
    public class EmailTemplateService : IEmailTemplateService
    {
        private readonly IWebHostEnvironment _env;

        public EmailTemplateService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> GetForgotPasswordTemplateAsync(string userName, string otp)
        {
            string templatePath = Path.Combine(_env.ContentRootPath, "Template", "EmailTemplates", "ForgotPassword.html");
            string htmlBody = await File.ReadAllTextAsync(templatePath);

            htmlBody = htmlBody.Replace("{{Username}}", userName);
            htmlBody = htmlBody.Replace("{{OTP}}", otp);
            return htmlBody;
        }

        public async Task<string> GetLoginAlertTemplateAsync(string userName, string ipAddress, string userAgent)
        {
            string templatePath = Path.Combine(_env.ContentRootPath, "Template", "EmailTemplates", "LoginAlertEmail.html");
            string htmlBody = await File.ReadAllTextAsync(templatePath);

            return htmlBody.Replace("{{UserName}}", userName)
                           .Replace("{{LoginTime}}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                           .Replace("{{IpAddress}}", ipAddress)
                           .Replace("{{DeviceBrowser}}", userAgent)
                           .Replace("{{ResetPasswordLink}}", "https://domain.com/reset-password");
        }

        public async Task<string> GetAdminCreatedUserTemplateAsync(string userName, string password)
        {
            string templatePath = Path.Combine(_env.ContentRootPath, "Template", "EmailTemplates", "AdminCreatedUser.html");
            string htmlBody = await File.ReadAllTextAsync(templatePath);

            htmlBody = htmlBody.Replace("{{Username}}", userName);
            htmlBody = htmlBody.Replace("{{Password}}", password);
            return htmlBody;
        }
    }
}
