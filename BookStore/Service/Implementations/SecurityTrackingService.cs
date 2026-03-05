using BookStore.Models.Enum;
using BookStore.Service.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using MimeKit.Tnef;
using StackExchange.Redis;
using System;

namespace BookStore.Service.Implementations
{
    public class SecurityTrackingService : ISecurityTrackingService
    {
        readonly IDatabase _redis;
        public SecurityTrackingService(IConnectionMultiplexer connectionMultiplexer)
        {
             _redis = connectionMultiplexer.GetDatabase();
        }
        private int MaxFailedAttempts = 5;
        private TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
        public async Task<bool> IsActionAllowedAsync(string key, AuthAction authAction)
        {

            string? failedCount = await _redis.StringGetAsync($"{authAction}_{key}");

            if (failedCount == null)
                return true;

            return int.Parse(failedCount) < MaxFailedAttempts;
        }

        public async Task<int> RecordFailedAttemptAsync(string key, AuthAction authAction)
        {
            string redisKey = $"{authAction}_{key}";
            string? failedCount = await _redis.StringGetAsync(redisKey);

            if (failedCount == null)
            {
                await _redis.StringSetAsync(redisKey, 1, LockoutDuration);
                return 1;
            }
            else
            {
                int newCount = int.Parse(failedCount) + 1;
                await _redis.StringSetAsync(redisKey, newCount, LockoutDuration);
                return newCount;
            }
        }

        public Task ResetAttemptsAsync(string key, AuthAction authAction)
        {
            string redisKey = $"{authAction}_{key}";
            return _redis.KeyDeleteAsync(redisKey);
        }
    }
}
