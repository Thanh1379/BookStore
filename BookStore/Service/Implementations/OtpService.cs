using BookStore.Service.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using System.Threading.Tasks;

namespace BookStore.Service.Implementations
{
    public class OtpService : IOtpService
    {
        private readonly IDistributedCache _distributedCache;
        public OtpService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }
        public string CreateOtp(string email)
        {
            // Generate a random 6-digit OTP
            string otp = Random.Shared.Next(100000, 999999).ToString();
            _distributedCache.SetStringAsync("Otp_" + email, otp, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30) // OTP expires in 30 seconds
            });
            return otp;
        }

        public async Task<bool> ValidateOtp(string email, string otp)
        {
            string? cachedOtp = await _distributedCache.GetStringAsync("Otp_" + email);
            
            if (cachedOtp == otp)
            {
                await _distributedCache.RemoveAsync("Otp_" + email); // Remove OTP after successful validation
                return true;
            }
            return false;
        }
    }
}
