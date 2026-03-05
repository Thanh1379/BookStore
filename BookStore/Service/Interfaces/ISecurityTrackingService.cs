using BookStore.Models.Enum;

namespace BookStore.Service.Interfaces
{
    public interface ISecurityTrackingService
    {
        Task<bool> IsActionAllowedAsync(string key, AuthAction authAction);
        Task<int> RecordFailedAttemptAsync(string key, AuthAction authAction);
        Task ResetAttemptsAsync(string key, AuthAction authAction);
    }
}
