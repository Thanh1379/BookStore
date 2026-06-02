using BookStore.Service.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace BookStore.Service.Implementations
{
    public class ResetPasswordTokenService : IResetPasswordTokenService
    {
        private readonly IDistributedCache _distributedCache;
        public ResetPasswordTokenService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }
        public string CreateResetPasswordToken(string email)
        {
            string resetPasswordToken = Guid.NewGuid().ToString();
            _distributedCache.SetStringAsync("ResetPasswordToken_" + email, resetPasswordToken, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) // Token expires in 5 minutes
            });
            return resetPasswordToken;
        }

        public async Task<bool> ValidateResetPasswordTokenAsync(string email, string token)
        {
            string? cachedToken = await _distributedCache.GetStringAsync("ResetPasswordToken_" + email);
            if (cachedToken == token)
            {
                return true;
            }
            return false;
        }

        public async Task RemoveResetPasswordTokenAsync(string email)
        {
            await _distributedCache.RemoveAsync("ResetPasswordToken_" + email);
        }
    }
}
