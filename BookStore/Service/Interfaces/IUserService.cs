using BookStore.Models.Common;
using BookStore.Models.Entities;
using BookStore.Models.Wrappers;
using BookStore.Models.ViewModels;

namespace BookStore.Service.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResult> Register(User user);
        Task<ServiceResult<string>> Login(string email, string password);
        Task<User?> GetUserProfileAsync(string username);
        Task<PagedResult<User>> GetUsersPagedAsync(int pageIndex, int pageSize);
        Task<User?> GetUserByIdAsync(string id);
        Task<bool> UpdateUserAsync(User user);
        Task<ServiceResult> UpdateUserDetailAsync(string userId, ProfileViewModel model);
        Task<UserDetail> GetOrCreateUserDetailAsync(string userId);
        Task<ServiceResult> ResetPasswordAsync(string email, string newPassword);
    }
}
