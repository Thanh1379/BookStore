using BookStore.Models.Common;
using BookStore.Models.Entities;

namespace BookStore.Service.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResult> Register(User user);
        Task<ServiceResult<string>> Login(string email, string password);
    }
}
